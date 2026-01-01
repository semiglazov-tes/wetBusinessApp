namespace WetBusinessApp.Application.Abstractions.Auth;

public interface IAuthSettings
{
    string Issuer { get; set; }
    string Audience { get; set; }
    TimeSpan AccessTokenExpires { get; set; }
    TimeSpan RefreshTokenExpires { get; set; }
    string SecretKey { get; set; }
    
}