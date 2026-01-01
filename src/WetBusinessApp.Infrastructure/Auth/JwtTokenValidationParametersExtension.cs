using Microsoft.IdentityModel.Tokens;

namespace WetBusinessApp.Infrastructure.Auth;

public static class JwtTokenValidationParametersExtension
{
    public static TokenValidationParameters Generate(
        this TokenValidationParameters parameters,
        SecurityKey securityKey,
        string issuer,
        string audience)
    {
        parameters.ValidateIssuer = true;
        parameters.ValidIssuer = issuer;

        parameters.ValidateAudience = true;
        parameters.ValidAudience = audience;

        parameters.ValidateLifetime = true;
        parameters.ValidateIssuerSigningKey = true;
        parameters.IssuerSigningKey = securityKey;
        parameters.ClockSkew = TimeSpan.FromSeconds(30);
        return parameters;
    }
}