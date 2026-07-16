using System;
using System.Collections.Generic;

namespace AuthService.Application.Admin.Queries.GetMenus;

public class MenuDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public string? Description { get; set; }
    public int Order { get; set; }
    public Guid? ParentId { get; set; }
    
    public List<MenuDto> Children { get; set; } = new List<MenuDto>();
}
