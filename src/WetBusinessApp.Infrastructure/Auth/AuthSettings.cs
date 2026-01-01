using System.Text;
using Microsoft.IdentityModel.Tokens;
using WetBusinessApp.Application.Abstractions.Auth;

namespace WetBusinessApp.Infrastructure.Auth;

public class AuthSettings:IAuthSettings
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public TimeSpan AccessTokenExpires { get; set; }
    public TimeSpan RefreshTokenExpires { get; set; }
    public string SecretKey { get; set;} = string.Empty;
}