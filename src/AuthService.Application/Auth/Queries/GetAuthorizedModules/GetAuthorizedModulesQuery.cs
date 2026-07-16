using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Queries.GetAuthorizedModules;

public record GetAuthorizedModulesQuery(Guid UserId) : IRequest<List<AuthorizedModuleDto>>;

public class GetAuthorizedModulesQueryHandler : IRequestHandler<GetAuthorizedModulesQuery, List<AuthorizedModuleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAuthorizedModulesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<AuthorizedModuleDto>> Handle(GetAuthorizedModulesQuery request, CancellationToken cancellationToken)
    {
        // 1. Fetch user with Roles and User-level overrides
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .Include(u => u.UserMenuPermissions)
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.RowStatus != false, cancellationToken);

        if (user == null)
            return new List<AuthorizedModuleDto>();

        var activeRoleIds = user.UserRoles
            .Where(ur => ur.RowStatus != false && ur.Status == true)
            .Select(ur => ur.RoleId)
            .ToList();

        // 2. Resolve role permissions (additive)
        var rolePermissions = await _context.RoleMenuPermissions
            .Where(rp => activeRoleIds.Contains(rp.RoleId) && rp.RowStatus != false && rp.Status == true)
            .ToListAsync(cancellationToken);

        var permMap = new Dictionary<Guid, ModulePermissionsDto>();

        foreach (var rp in rolePermissions)
        {
            if (!permMap.TryGetValue(rp.MenuId, out var perm))
            {
                perm = new ModulePermissionsDto();
                permMap[rp.MenuId] = perm;
            }

            perm.CanRead |= rp.CanRead;
            perm.CanCreate |= rp.CanCreate;
            perm.CanUpdate |= rp.CanUpdate;
            perm.CanDelete |= rp.CanDelete;
            perm.CanGivePermission |= rp.CanGivePermission;
        }

        // 3. Apply user-specific overrides (replacing role permissions for those specific menus)
        var userOverrides = user.UserMenuPermissions
            .Where(up => up.RowStatus != false && up.Status == true)
            .ToList();

        foreach (var up in userOverrides)
        {
            var perm = new ModulePermissionsDto
            {
                CanRead = up.CanRead,
                CanCreate = up.CanCreate,
                CanUpdate = up.CanUpdate,
                CanDelete = up.CanDelete,
                CanGivePermission = up.CanGivePermission
            };
            permMap[up.MenuId] = perm;
        }

        // 4. Fetch all active Menus/Modules
        var allMenus = await _context.Menus
            .AsNoTracking()
            .Where(m => m.RowStatus != false && m.Status == true)
            .OrderBy(m => m.Order)
            .ToListAsync(cancellationToken);

        // 5. Filter and Map to DTOs
        // We only include menus where CanRead is true
        var authorizedMenus = allMenus
            .Where(m => permMap.TryGetValue(m.Id, out var p) && p.CanRead)
            .Select(m => new AuthorizedModuleDto
            {
                Id = m.Id,
                Name = m.Name,
                Path = m.Path,
                Icon = m.Icon,
                Description = m.Description,
                Order = m.Order,
                ParentId = m.ParentId,
                Permissions = permMap[m.Id]
            })
            .ToList();

        // 6. Build Tree Structure
        var menuDictionary = authorizedMenus.ToDictionary(m => m.Id);
        var rootModules = new List<AuthorizedModuleDto>();

        foreach (var module in authorizedMenus)
        {
            if (module.ParentId.HasValue && menuDictionary.TryGetValue(module.ParentId.Value, out var parent))
            {
                parent.Children.Add(module);
            }
            else
            {
                // If it's a root or its parent is not authorized/available, treat as root
                rootModules.Add(module);
            }
        }

        return rootModules;
    }
}
