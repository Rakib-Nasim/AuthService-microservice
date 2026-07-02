using System;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Commands.ResetPassword;

public record ResetPasswordCommand(string Email, string ResetToken, string NewPassword) : IRequest<bool>;

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public ResetPasswordCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<bool> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var storedToken = await _tokenService.GetResetTokenAsync(request.Email);

        if (storedToken == null || storedToken != request.ResetToken)
        {
            throw new ArgumentException("Invalid or expired password reset token.");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.RowStatus != false, cancellationToken);

        if (user == null)
        {
            return false;
        }

        // Hash and save new password
        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.UpdatedBy = "password-reset";
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Delete reset token
        await _tokenService.DeleteResetTokenAsync(request.Email);

        // Revoke active sessions (Technique B)
        await _tokenService.RevokeRefreshTokenAsync(user.Id.ToString());

        return true;
    }
}
