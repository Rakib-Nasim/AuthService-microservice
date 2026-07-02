using System;
using AuthService.Domain.Common;

namespace AuthService.Domain.Entities;

public class UserMenuPermission : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid MenuId { get; set; }
    public Menu Menu { get; set; } = null!;

    public bool CanRead { get; set; }
    public bool CanWrite { get; set; }
    public bool CanGetById { get; set; }
    public bool CanGetAll { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
}
