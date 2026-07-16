using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Queries.GetMyPermissions;

public record GetMyPermissionsQuery(Guid UserId) : IRequest<List<MenuPermissionDto>>;

public class MenuPermissionDto
{
    public Guid MenuId { get; set; }
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool CanRead { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
    public bool CanGivePermission { get; set; }
}

public class GetMyPermissionsQueryHandler : IRequestHandler<GetMyPermissionsQuery, List<MenuPermissionDto>>
{
    private readonly IApplicationDbContext _context;

    public GetMyPermissionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MenuPermissionDto>> Handle(GetMyPermissionsQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .Include(u => u.UserMenuPermissions)
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.RowStatus != false, cancellationToken);

        if (user == null)
            return new List<MenuPermissionDto>();

        var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();

        var rolePermissions = await _context.RoleMenuPermissions
            .Include(rp => rp.Menu)
            .Where(rp => roleIds.Contains(rp.RoleId) && rp.RowStatus != false)
            .ToListAsync(cancellationToken);

        var menuDict = new Dictionary<Guid, MenuPermissionDto>();

        // 1. Apply role permissions (additive across roles)
        foreach (var rp in rolePermissions)
        {
            if (!menuDict.TryGetValue(rp.MenuId, out var perm))
            {
                perm = new MenuPermissionDto
                {
                    MenuId = rp.MenuId,
                    Path = rp.Menu.Path,
                    Name = rp.Menu.Name
                };
                menuDict[rp.MenuId] = perm;
            }

            perm.CanRead |= rp.CanRead;
            perm.CanCreate |= rp.CanCreate;
            perm.CanUpdate |= rp.CanUpdate;
            perm.CanDelete |= rp.CanDelete;
            perm.CanGivePermission |= rp.CanGivePermission;
        }

        // 2. Apply user-specific permissions (overrides)
        var userPermissions = user.UserMenuPermissions.Where(up => up.RowStatus != false).ToList();
        
        // We also need to fetch menus for user-specific permissions if they weren't in role permissions
        var userPermMenuIds = userPermissions.Select(up => up.MenuId).Except(menuDict.Keys).ToList();
        var additionalMenus = await _context.Menus
            .Where(m => userPermMenuIds.Contains(m.Id) && m.RowStatus != false)
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        foreach (var up in userPermissions)
        {
            if (!menuDict.TryGetValue(up.MenuId, out var perm))
            {
                if (additionalMenus.TryGetValue(up.MenuId, out var menu))
                {
                    perm = new MenuPermissionDto
                    {
                        MenuId = up.MenuId,
                        Path = menu.Path,
                        Name = menu.Name
                    };
                    menuDict[up.MenuId] = perm;
                }
                else
                {
                    continue; // Should not happen if data is consistent
                }
            }

            // User overrides everything
            perm.CanRead = up.CanRead;
            perm.CanCreate = up.CanCreate;
            perm.CanUpdate = up.CanUpdate;
            perm.CanDelete = up.CanDelete;
            perm.CanGivePermission = up.CanGivePermission;
        }

        return menuDict.Values.ToList();
    }
}
