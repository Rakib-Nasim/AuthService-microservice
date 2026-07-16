using System;
using System.Collections.Generic;

namespace AuthService.Application.Auth.Queries.GetAuthorizedModules;

public class AuthorizedModuleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string? Description { get; set; }
    public int Order { get; set; }
    public Guid? ParentId { get; set; }
    
    public ModulePermissionsDto Permissions { get; set; } = new();
    public List<AuthorizedModuleDto> Children { get; set; } = new();
}

public class ModulePermissionsDto
{
    public bool CanRead { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
    public bool CanGivePermission { get; set; }
}
