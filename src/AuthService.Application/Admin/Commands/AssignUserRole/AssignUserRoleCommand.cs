using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

using System.Collections.Generic;

namespace AuthService.Application.Admin.Commands.AssignUserRole;

public record AssignUserRoleCommand(Guid UserId, List<Guid> RoleIds, string CurrentUserId) : IRequest<bool>;

public class AssignUserRoleCommandHandler : IRequestHandler<AssignUserRoleCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public AssignUserRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AssignUserRoleCommand request, CancellationToken cancellationToken)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId && u.RowStatus != false, cancellationToken);
        if (!userExists) return false;

        var rolesExist = await _context.Roles.CountAsync(r => request.RoleIds.Contains(r.Id) && r.RowStatus != false, cancellationToken);
        if (request.RoleIds.Any() && rolesExist != request.RoleIds.Distinct().Count()) return false;

        // Clear existing roles for this user
        var existingUserRoles = await _context.UserRoles
            .Where(ur => ur.UserId == request.UserId)
            .ToListAsync(cancellationToken);
            
        _context.UserRoles.RemoveRange(existingUserRoles);

        var newUserRoles = request.RoleIds.Distinct().Select(roleId => new UserRole
        {
            UserId = request.UserId,
            RoleId = roleId,
            CreatedBy = request.CurrentUserId,
            CreatedAt = DateTime.UtcNow,
            RowStatus = true,
            Status = true
        }).ToList();

        _context.UserRoles.AddRange(newUserRoles);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
