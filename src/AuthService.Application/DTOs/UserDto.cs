using System;
using System.Collections.Generic;

namespace AuthService.Application.DTOs;

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool Status { get; set; }

    public List<UserRoleDto> UserRoles { get; set; } = new();
    public List<UserMenuPermissionDto> UserMenuPermissions { get; set; } = new();
}

public class UserRoleDto
{
    public Guid RoleId { get; set; }
    public RoleDto? Role { get; set; }
}

public class UserMenuPermissionDto
{
    public Guid UserId { get; set; }
    public Guid MenuId { get; set; }
    public bool CanRead { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
    public bool CanGivePermission { get; set; }
}
