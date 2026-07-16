using System;
using System.Collections.Generic;

namespace AuthService.Application.DTOs;

public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool Status { get; set; }
    public List<RoleMenuPermissionDto> RoleMenuPermissions { get; set; } = new();
}

public class RoleMenuPermissionDto
{
    public Guid RoleId { get; set; }
    public Guid MenuId { get; set; }
    public bool CanRead { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
    public bool CanGivePermission { get; set; }
}
