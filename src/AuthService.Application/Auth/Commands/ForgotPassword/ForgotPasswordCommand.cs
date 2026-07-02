using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Commands.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<string>;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ITokenService _tokenService;

    public ForgotPasswordCommandHandler(
        IApplicationDbContext context,
        IEmailService emailService,
        ITokenService tokenService)
    {
        _context = context;
        _emailService = emailService;
        _tokenService = tokenService;
    }

    public async Task<string> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.RowStatus != false, cancellationToken);

        if (user == null)
        {
            throw new ArgumentException("No active account found with the provided email address.");
        }

        // Generate dynamic 6-digit numeric reset token
        var randomBytes = new byte[4];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        var tokenValue = (BitConverter.ToUInt32(randomBytes, 0) % 900000 + 100000).ToString(); // 100000 to 999999

        var expiry = TimeSpan.FromMinutes(15);
        await _tokenService.StoreResetTokenAsync(request.Email, tokenValue, expiry);

        // Send Email using System Email
        var subject = "Password Reset Request - Microservice Demo";
        var body = $@"
            <h2>Password Reset Request</h2>
            <p>You requested a password reset. Please use the following code to reset your password:</p>
            <h3 style='color: #2b78e4; font-size: 24px; letter-spacing: 2px;'>{tokenValue}</h3>
            <p>This code is valid for 15 minutes. If you did not request this, please ignore this email.</p>";

        await _emailService.SendEmailAsync(request.Email, subject, body);

        return tokenValue;
    }
}
