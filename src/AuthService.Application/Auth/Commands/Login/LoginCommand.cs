using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AuthService.Application.Common.Interfaces;
using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Application.Auth.Commands.Login;

public record LoginCommand(string Username, string Password, string PublicKeyXml, string DeviceId, string UserAgent, string LastActiveIp) : IRequest<AuthResponse?>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse?>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // 1. Fetch user with Roles and User-level overrides
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .Include(u => u.UserMenuPermissions)
                .ThenInclude(ump => ump.Menu)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.RowStatus != false && u.Status == true, cancellationToken);

        if (user == null)
        {
            return null;
        }

        // 2. Verify password hash
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return null;
        }

        // 3. Resolve user active roles
        var activeUserRoles = user.UserRoles
            .Where(ur => ur.RowStatus != false && ur.Status == true && ur.Role.RowStatus != false && ur.Role.Status == true)
            .ToList();
        var roles = activeUserRoles.Select(ur => ur.Role.Name).ToList();

        // 4. Resolve menu permissions
        var roleIds = activeUserRoles.Select(ur => ur.RoleId).ToList();

        // Get all role menu permissions for this user's roles
        var rolePermissions = await _context.RoleMenuPermissions
            .Include(rmp => rmp.Menu)
            .Where(rmp => roleIds.Contains(rmp.RoleId) && rmp.RowStatus != false && rmp.Status == true && rmp.Menu.RowStatus != false && rmp.Menu.Status == true)
            .ToListAsync(cancellationToken);

        // Group role permissions by Menu ID and aggregate flags (Logical OR)
        var menuPermissionsMap = new Dictionary<Guid, (string MenuName, bool Read, bool Write, bool GetById, bool GetAll, bool Update, bool Delete)>();

        foreach (var rp in rolePermissions)
        {
            if (!menuPermissionsMap.ContainsKey(rp.MenuId))
            {
                menuPermissionsMap[rp.MenuId] = (rp.Menu.Name, rp.CanRead, rp.CanWrite, rp.CanGetById, rp.CanGetAll, rp.CanUpdate, rp.CanDelete);
            }
            else
            {
                var existing = menuPermissionsMap[rp.MenuId];
                menuPermissionsMap[rp.MenuId] = (
                    existing.MenuName,
                    existing.Read || rp.CanRead,
                    existing.Write || rp.CanWrite,
                    existing.GetById || rp.CanGetById,
                    existing.GetAll || rp.CanGetAll,
                    existing.Update || rp.CanUpdate,
                    existing.Delete || rp.CanDelete
                );
            }
        }

        // Apply User-level overrides (if any exist and are active, they replace the role permissions for that menu)
        foreach (var overridePermission in user.UserMenuPermissions.Where(ump => ump.RowStatus != false && ump.Status == true && ump.Menu.RowStatus != false && ump.Menu.Status == true))
        {
            menuPermissionsMap[overridePermission.MenuId] = (
                overridePermission.Menu.Name,
                overridePermission.CanRead,
                overridePermission.CanWrite,
                overridePermission.CanGetById,
                overridePermission.CanGetAll,
                overridePermission.CanUpdate,
                overridePermission.CanDelete
            );
        }

        // 5. Generate claims based on resolved menu permissions
        var permissionClaims = new List<string>();
        foreach (var kvp in menuPermissionsMap.Values)
        {
            var menuName = kvp.MenuName;
            if (kvp.Read)    permissionClaims.Add($"{menuName}.Read");
            if (kvp.Write)   permissionClaims.Add($"{menuName}.Write");
            if (kvp.GetById) permissionClaims.Add($"{menuName}.GetById");
            if (kvp.GetAll)  permissionClaims.Add($"{menuName}.GetAll");
            if (kvp.Update)  permissionClaims.Add($"{menuName}.Update");
            if (kvp.Delete)  permissionClaims.Add($"{menuName}.Delete");
        }

        // 6. Generate access and refresh tokens
        var authResponse = _tokenService.GenerateTokens(user, roles, permissionClaims, request.PublicKeyXml, request.DeviceId, request.UserAgent);

        // 7. Save UserPublicKey database record mapping Device details and active RefreshToken for auditing
        var userPublicKey = new UserPublicKey
        {
            UserId = user.Id,
            PublicKeyXml = request.PublicKeyXml,
            DeviceId = request.DeviceId,
            UserAgent = request.UserAgent,
            LastActiveIp = request.LastActiveIp,
            Token = authResponse.RefreshToken,
            ExpiryDate = authResponse.ExpiresAt,
            CreatedBy = user.Username,
            CreatedAt = DateTime.UtcNow,
            RowStatus = true,
            Status = true
        };

        _context.UserPublicKeys.Add(userPublicKey);
        await _context.SaveChangesAsync(cancellationToken);

        return authResponse;
    }
}
