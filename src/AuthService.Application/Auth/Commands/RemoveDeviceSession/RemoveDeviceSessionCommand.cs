using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Commands.RemoveDeviceSession;

public record RemoveDeviceSessionCommand(Guid UserId, string Password) : IRequest<bool>;

public class RemoveDeviceSessionCommandHandler : IRequestHandler<RemoveDeviceSessionCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public RemoveDeviceSessionCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<bool> Handle(RemoveDeviceSessionCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId && u.RowStatus != false, cancellationToken);

        if (user == null)
        {
            return false;
        }

        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new ArgumentException("Incorrect password verification.");
        }

        // Revoke active sessions (Technique B)
        await _tokenService.RevokeRefreshTokenAsync(user.Id.ToString());

        return true;
    }
}
