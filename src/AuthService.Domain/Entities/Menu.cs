using System;
using AuthService.Domain.Common;

namespace AuthService.Domain.Entities;

public class Menu : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
}
