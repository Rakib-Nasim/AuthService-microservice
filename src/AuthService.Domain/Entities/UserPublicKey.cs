using System;
using AuthService.Domain.Common;

namespace AuthService.Domain.Entities;

public class UserPublicKey : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    // Cryptographic Public Key in XML format (used for verification)
    public string PublicKeyXml { get; set; } = string.Empty;
    
    // Audit information (stored ONLY for tracking)
    public string DeviceId { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string LastActiveIp { get; set; } = string.Empty;

    // Active token bindings
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiryDate { get; set; }
}
