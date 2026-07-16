using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Commands.SetRoleMenuPermission;

public record SetRoleMenuPermissionCommand(
    Guid RoleId,
    Guid MenuId,
    bool CanRead,
    bool CanCreate,
    bool CanUpdate,
    bool CanDelete,
    bool CanGivePermission,
    string CurrentUserId
) : IRequest<bool>;

public class SetRoleMenuPermissionCommandHandler : IRequestHandler<SetRoleMenuPermissionCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public SetRoleMenuPermissionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(SetRoleMenuPermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _context.RoleMenuPermissions
            .FirstOrDefaultAsync(p => p.RoleId == request.RoleId && p.MenuId == request.MenuId, cancellationToken);

        if (permission == null)
        {
            permission = new RoleMenuPermission
            {
                RoleId = request.RoleId,
                MenuId = request.MenuId,
                CanRead = request.CanRead,
                CanCreate = request.CanCreate,
                CanUpdate = request.CanUpdate,
                CanDelete = request.CanDelete,
                CanGivePermission = request.CanGivePermission,
                CreatedBy = request.CurrentUserId,
                CreatedAt = DateTime.UtcNow,
                RowStatus = true,
                Status = true
            };
            _context.RoleMenuPermissions.Add(permission);
        }
        else
        {
            permission.CanRead = request.CanRead;
            permission.CanCreate = request.CanCreate;
            permission.CanUpdate = request.CanUpdate;
            permission.CanDelete = request.CanDelete;
            permission.CanGivePermission = request.CanGivePermission;
            permission.UpdatedBy = request.CurrentUserId;
            permission.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
