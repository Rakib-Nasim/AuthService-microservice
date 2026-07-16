using System;
using AuthService.Domain.Common;

namespace AuthService.Domain.Entities;

public class Menu : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string? Description { get; set; }
    public int Order { get; set; }
    
    public Guid? ParentId { get; set; }
    public Menu? Parent { get; set; }
    
    public ICollection<Menu> Children { get; set; } = new List<Menu>();
    public ICollection<RoleMenuPermission> RoleMenuPermissions { get; set; } = new List<RoleMenuPermission>();
    public ICollection<UserMenuPermission> UserMenuPermissions { get; set; } = new List<UserMenuPermission>();
}
