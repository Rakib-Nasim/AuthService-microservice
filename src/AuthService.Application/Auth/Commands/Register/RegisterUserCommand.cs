using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Commands.Register;

public record RegisterUserCommand(string Username, string Password, string Email, string? PhoneNumber = null) : IRequest<Guid>;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterUserCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _context.Users.AnyAsync(u => u.Username == request.Username, cancellationToken);
        if (existingUser)
        {
            throw new Exception($"Username '{request.Username}' is already taken.");
        }

        // Hash Password
        var passwordHash = _passwordHasher.HashPassword(request.Password);

        var newUser = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            PasswordHash = passwordHash,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            CreatedBy = "self-register",
            CreatedAt = DateTime.UtcNow,
            RowStatus = true,
            Status = true
        };

        _context.Users.Add(newUser);

        // Find standard "User" role to link
        var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "User", cancellationToken);
        if (userRole != null)
        {
            _context.UserRoles.Add(new UserRole
            {
                UserId = newUser.Id,
                RoleId = userRole.Id,
                CreatedBy = "self-register",
                CreatedAt = DateTime.UtcNow,
                RowStatus = true,
                Status = true
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        return newUser.Id;
    }
}
