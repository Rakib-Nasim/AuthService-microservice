using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using MediatR;

namespace AuthService.Application.Auth.Commands.Refresh;

public record RefreshTokenCommand(string AccessToken, string RefreshToken, string PublicKeyXml, string DeviceId, string UserAgent) : IRequest<AuthResponse?>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse?>
{
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public async Task<AuthResponse?> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        return await _tokenService.RefreshTokenAsync(request.AccessToken, request.RefreshToken, request.PublicKeyXml, request.DeviceId, request.UserAgent);
    }
}
