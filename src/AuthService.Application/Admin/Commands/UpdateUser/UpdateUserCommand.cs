using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Admin.Commands.UpdateUser;

public record UpdateUserCommand(Guid Id, string Username, string Email, string? PhoneNumber, string CurrentUserId) : IRequest<bool>;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id && u.RowStatus != false, cancellationToken);

        if (user == null)
        {
            return false;
        }

        // Validate unique username if changed
        if (user.Username != request.Username)
        {
            var usernameExists = await _context.Users
                .AnyAsync(u => u.Username == request.Username && u.Id != request.Id && u.RowStatus != false, cancellationToken);
            if (usernameExists)
            {
                throw new Exception($"Username '{request.Username}' is already taken.");
            }
        }

        user.Username = request.Username;
        user.Email = request.Email;
        user.PhoneNumber = request.PhoneNumber;
        user.UpdatedBy = request.CurrentUserId;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
