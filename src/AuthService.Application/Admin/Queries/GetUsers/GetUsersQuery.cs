using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Queries.GetUsers;

public record GetUsersQuery : IRequest<List<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserMenuPermissions)
            .Where(u => u.RowStatus != false)
            .OrderBy(u => u.Username)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                CreatedBy = u.CreatedBy,
                CreatedAt = u.CreatedAt,
                UpdatedBy = u.UpdatedBy,
                UpdatedAt = u.UpdatedAt,
                Status = u.Status,
                UserRoles = u.UserRoles.Select(ur => new UserRoleDto
                {
                    RoleId = ur.RoleId,
                    Role = ur.Role != null ? new RoleDto
                    {
                        Id = ur.Role.Id,
                        Name = ur.Role.Name
                    } : null
                }).ToList(),
                UserMenuPermissions = u.UserMenuPermissions.Select(ump => new UserMenuPermissionDto
                {
                    UserId = ump.UserId,
                    MenuId = ump.MenuId,
                    CanRead = ump.CanRead,
                    CanCreate = ump.CanCreate,
                    CanUpdate = ump.CanUpdate,
                    CanDelete = ump.CanDelete,
                    CanGivePermission = ump.CanGivePermission
                }).ToList()
            })
            .ToListAsync(cancellationToken);
    }
}
