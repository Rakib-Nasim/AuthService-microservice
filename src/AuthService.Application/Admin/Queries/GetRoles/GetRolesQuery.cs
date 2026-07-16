using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Queries.GetRoles;

public record GetRolesQuery : IRequest<List<RoleDto>>;

public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, List<RoleDto>>
{
    private readonly IApplicationDbContext _context;

    public GetRolesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Roles
            .Include(r => r.RoleMenuPermissions)
            .Where(r => r.RowStatus != false)
            .OrderBy(r => r.Name)
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                CreatedBy = r.CreatedBy,
                CreatedAt = r.CreatedAt,
                Status = r.Status,
                RoleMenuPermissions = r.RoleMenuPermissions.Select(rmp => new RoleMenuPermissionDto
                {
                    RoleId = rmp.RoleId,
                    MenuId = rmp.MenuId,
                    CanRead = rmp.CanRead,
                    CanCreate = rmp.CanCreate,
                    CanUpdate = rmp.CanUpdate,
                    CanDelete = rmp.CanDelete,
                    CanGivePermission = rmp.CanGivePermission
                }).ToList()
            })
            .ToListAsync(cancellationToken);
    }
}
