using System;
using System.Threading.Tasks;
using AuthService.Application.Auth.Commands.Login;
using AuthService.Application.Auth.Commands.Refresh;
using AuthService.Application.Auth.Commands.Register;
using AuthService.Application.Common.Models;
using AuthService.Application.DTOs;
using MediatR;
using System.Linq;
using AuthService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using AuthService.Application.Auth.Queries.GetAuthorizedModules;
using Microsoft.AspNetCore.Authorization;

namespace AuthService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IApplicationDbContext _context;

    public AuthController(IMediator mediator, IApplicationDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    [Authorize]
    [HttpGet("navigation")]
    public async Task<IActionResult> GetNavigation()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value
            ?? User.FindFirst("uid")?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return StatusCode(401, new ApiResponse<object>(success: false, message: "Unauthorized: User ID claim missing.", statusCode: 401));
        }

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return StatusCode(400, new ApiResponse<object>(success: false, message: $"Invalid User ID format: {userIdClaim}", statusCode: 400));
        }

        var query = new GetAuthorizedModulesQuery(userId);
        var modules = await _mediator.Send(query);

        return Ok(new ApiResponse<List<AuthorizedModuleDto>>(modules, message: "Authorized navigation structure retrieved successfully."));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var deviceId = Request.Headers["X-Device-Id"].FirstOrDefault() ?? "unknown-device";
        var userAgent = Request.Headers["User-Agent"].FirstOrDefault() ?? "unknown-agent";
        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown-ip";

        var command = new LoginCommand(request.Username, request.Password, request.PublicKeyXml, deviceId, userAgent, clientIp);
        var response = await _mediator.Send(command);

        if (response is null)
        {
            return StatusCode(401, new ApiResponse<AuthResponse>(success: false, message: "Invalid credentials", statusCode: 401));
        }

        return Ok(new ApiResponse<AuthResponse>(response, message: "Login successful"));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var deviceId = Request.Headers["X-Device-Id"].FirstOrDefault() ?? "unknown-device";
        var userAgent = Request.Headers["User-Agent"].FirstOrDefault() ?? "unknown-agent";

        var command = new RefreshTokenCommand(request.AccessToken, request.RefreshToken, request.PublicKeyXml, deviceId, userAgent);
        var response = await _mediator.Send(command);

        if (response is null)
        {
            return StatusCode(401, new ApiResponse<AuthResponse>(success: false, message: "Invalid or expired refresh token", statusCode: 401));
        }

        return Ok(new ApiResponse<AuthResponse>(response, message: "Token refreshed successfully"));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterUserCommand(request.Username, request.Password, request.Email, request.PhoneNumber);
        var userId = await _mediator.Send(command);
        return Ok(new ApiResponse<Guid>(userId, message: "User successfully registered with default role 'User'."));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var command = new AuthService.Application.Auth.Commands.ForgotPassword.ForgotPasswordCommand(request.Email);
        var token = await _mediator.Send(command);
        
        // We return the token in the API for development ease, but it's also sent to their email
        return Ok(new ApiResponse<string>(token, message: $"Reset token successfully sent to {request.Email}."));
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var command = new AuthService.Application.Auth.Commands.ResetPassword.ResetPasswordCommand(request.Email, request.ResetToken, request.NewPassword);
        var success = await _mediator.Send(command);
        if (!success)
        {
            return BadRequest(new ApiResponse<object>(success: false, message: "Could not reset password. Please verify input data.", statusCode: 400));
        }
        return Ok(new ApiResponse<object>(success: true, message: "Password has been successfully reset. Active sessions are revoked."));
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return StatusCode(401, new ApiResponse<object>(success: false, message: "Unauthorized access.", statusCode: 401));
        }

        var command = new AuthService.Application.Auth.Commands.ChangePassword.ChangePasswordCommand(Guid.Parse(userIdClaim), request.OldPassword, request.NewPassword);
        var success = await _mediator.Send(command);
        if (!success)
        {
            return BadRequest(new ApiResponse<object>(success: false, message: "Could not change password.", statusCode: 400));
        }
        return Ok(new ApiResponse<object>(success: true, message: "Password has been successfully changed."));
    }

    [HttpPost("remove-device")]
    public async Task<IActionResult> RemoveDevice([FromBody] RemoveDeviceRequest request)
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return StatusCode(401, new ApiResponse<object>(success: false, message: "Unauthorized access.", statusCode: 401));
        }

        var command = new AuthService.Application.Auth.Commands.RemoveDeviceSession.RemoveDeviceSessionCommand(Guid.Parse(userIdClaim), request.Password);
        var success = await _mediator.Send(command);
        if (!success)
        {
            return BadRequest(new ApiResponse<object>(success: false, message: "Could not remove device session.", statusCode: 400));
        }
        return Ok(new ApiResponse<object>(success: true, message: "Active refresh token session has been successfully revoked."));
    }

    [HttpGet("sessions")]
    public async Task<IActionResult> GetSessions()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return StatusCode(401, new ApiResponse<object>(success: false, message: "Unauthorized access.", statusCode: 401));
        }

        var userId = Guid.Parse(userIdClaim);
        var sessions = await _context.UserPublicKeys
            .Where(k => k.UserId == userId && k.RowStatus != false)
            .Select(k => new {
                k.Id,
                k.DeviceId,
                k.UserAgent,
                k.LastActiveIp,
                k.CreatedAt,
                k.ExpiryDate
            })
            .ToListAsync();

        return Ok(new ApiResponse<object>(sessions, message: "Active sessions retrieved successfully."));
    }

    [HttpGet("my-permissions")]
    public async Task<IActionResult> GetMyPermissions()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return StatusCode(401, new ApiResponse<object>(success: false, message: "Unauthorized access.", statusCode: 401));
        }

        var query = new AuthService.Application.Auth.Queries.GetMyPermissions.GetMyPermissionsQuery(Guid.Parse(userIdClaim));
        var permissions = await _mediator.Send(query);

        return Ok(new ApiResponse<object>(permissions, message: "User permissions retrieved successfully."));
    }
}

public class ForgotPasswordRequest
{
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;
    public string ResetToken { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

public class RemoveDeviceRequest
{
    public string Password { get; set; } = string.Empty;
}
