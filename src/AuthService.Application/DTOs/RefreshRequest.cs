namespace AuthService.Application.DTOs;

public class RefreshRequest
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string PublicKeyXml { get; set; } = string.Empty;
}
