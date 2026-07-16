using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using System.Collections.Generic;

namespace AuthService.Authorization;

public enum MenuAction
{
    Read,
    Create,
    Update,
    Delete,
    GivePermission
}

public class MenuPermissionRequirement : IAuthorizationRequirement
{
}

public class MenuPermissionHandler : AuthorizationHandler<MenuPermissionRequirement>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public MenuPermissionHandler(IApplicationDbContext dbContext, IHttpContextAccessor httpContextAccessor)
    {
        _dbContext = dbContext;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MenuPermissionRequirement requirement)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return;

        // Retrieve headers sent by Gateway
        var userIdHeader = httpContext.Request.Headers["X-User-Id"].FirstOrDefault();
        var roleIdHeader = httpContext.Request.Headers["X-Role-Id"].FirstOrDefault();
        var roleName = httpContext.Request.Headers["X-User-Role"].FirstOrDefault();

        if (!Guid.TryParse(userIdHeader, out var userId))
        {
            // If we don't have valid user info, they can't be authorized
            return;
        }

        Guid roleId;
        if (!Guid.TryParse(roleIdHeader, out var parsedRoleId))
        {
            // Retrieve Role ID from UserRoles table in DB using UserId
            var userRole = await _dbContext.UserRoles
                .AsNoTracking()
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RowStatus != false);
            
            if (userRole == null)
            {
                return;
            }
            roleId = userRole.RoleId;
        }
        else
        {
            roleId = parsedRoleId;
        }

        // Determine menu path from current request
        var path = httpContext.Request.Path.Value ?? string.Empty;

        var normalizedPath = path;
        if (path.Contains("role-permissions", StringComparison.OrdinalIgnoreCase))
        {
            normalizedPath = "/roles";
        }
        else if (path.Contains("user-permissions", StringComparison.OrdinalIgnoreCase))
        {
            normalizedPath = "/users";
        }

        // Find the menu matching this path (fuzzy match last segment of frontend path to API path)
        var menus = await _dbContext.Menus.AsNoTracking().Where(m => m.RowStatus != false).ToListAsync();
        
        var matchingMenu = menus
            .Where(m => !string.IsNullOrEmpty(m.Path) && 
                   normalizedPath.Contains(m.Path.Split('/').LastOrDefault() ?? "XYZ_UNMATCHABLE", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.Path.Length) // longest match first
            .FirstOrDefault();

        if (matchingMenu == null)
        {
            // If no menu matches the path, we might allow it (not a menu-controlled route) or deny it.
            // Let's assume if it's not registered as a menu, it doesn't require dynamic menu permissions.
            context.Succeed(requirement);
            return;
        }

        // Check User specific overrides first
        var userPermission = await _dbContext.UserMenuPermissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId && p.MenuId == matchingMenu.Id && p.RowStatus != false);

        var requiredAction = httpContext.Request.Method.ToUpper() switch
        {
            "GET" => MenuAction.Read,
            "POST" => MenuAction.Create,
            "PUT" => MenuAction.Update,
            "DELETE" => MenuAction.Delete,
            _ => MenuAction.Read
        };

        if (path.Contains("permissions", StringComparison.OrdinalIgnoreCase))
        {
            requiredAction = MenuAction.GivePermission;
        }

        if (userPermission != null)
        {
            if (HasPermission(userPermission, requiredAction))
            {
                context.Succeed(requirement);
                return;
            }
            else
            {
                context.Fail();
                return;
            }
        }

        // Check Role permissions
        var rolePermission = await _dbContext.RoleMenuPermissions
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.RoleId == roleId && p.MenuId == matchingMenu.Id && p.RowStatus != false);

        if (rolePermission != null && HasPermission(rolePermission, requiredAction))
        {
            context.Succeed(requirement);
            return;
        }

        context.Fail();
    }

    private bool HasPermission(dynamic permission, MenuAction action)
    {
        return action switch
        {
            MenuAction.Read => permission.CanRead,
            MenuAction.Create => permission.CanCreate,
            MenuAction.Update => permission.CanUpdate,
            MenuAction.Delete => permission.CanDelete,
            MenuAction.GivePermission => permission.CanGivePermission,
            _ => false
        };
    }
}
