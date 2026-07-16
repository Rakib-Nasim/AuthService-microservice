using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Commands.SetUserMenuPermission;

public record SetUserMenuPermissionCommand(
    Guid UserId,
    Guid MenuId,
    bool CanRead,
    bool CanCreate,
    bool CanUpdate,
    bool CanDelete,
    bool CanGivePermission,
    string CurrentUserId
) : IRequest<bool>;

public class SetUserMenuPermissionCommandHandler : IRequestHandler<SetUserMenuPermissionCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public SetUserMenuPermissionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(SetUserMenuPermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _context.UserMenuPermissions
            .FirstOrDefaultAsync(p => p.UserId == request.UserId && p.MenuId == request.MenuId, cancellationToken);

        if (permission == null)
        {
            permission = new UserMenuPermission
            {
                UserId = request.UserId,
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
            _context.UserMenuPermissions.Add(permission);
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
