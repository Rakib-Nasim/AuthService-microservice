using System;

namespace AuthService.Domain.Common;

public abstract class BaseEntity
{
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool? RowStatus { get; set; } = true; // true = active (not deleted), false = soft-deleted
    public bool Status { get; set; } = true; // true = active, false = inactive
}
