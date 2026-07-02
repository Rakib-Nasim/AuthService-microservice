using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Commands.CreateRole;

public record CreateRoleCommand(string Name, string CurrentUserId) : IRequest<Guid>;

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreateRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var roleExists = await _context.Roles.AnyAsync(r => r.Name == request.Name, cancellationToken);
        if (roleExists)
        {
            throw new Exception($"Role '{request.Name}' already exists.");
        }

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            CreatedBy = request.CurrentUserId,
            CreatedAt = DateTime.UtcNow,
            RowStatus = true,
            Status = true
        };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync(cancellationToken);

        return role.Id;
    }
}
