using Microsoft.AspNetCore.Mvc;
using WetBusinessApp.Application.Abstractions.Auth;

namespace WetBusinessApp.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TokenController:ControllerBase
{
    private readonly IRefreshTokenUseCase _refreshTokenUseCase;

    public TokenController(IRefreshTokenUseCase refreshTokenUseCase)
    {
        _refreshTokenUseCase = refreshTokenUseCase;
    }

    [HttpPost("refresh")]
    public async Task<IResult> Refresh()
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
            return Results.BadRequest("Отсутствует refresh token");

        var refreshResult = await _refreshTokenUseCase.ExecuteAsync(refreshToken);
        if (!refreshResult.IsSuccess)
            return Results.BadRequest(refreshResult.Error);

        // Rotation: новый refresh token кладём обратно в cookie
        Response.Cookies.Append("refreshToken", refreshResult.Value.RefreshToken, BuildRefreshCookieOptions());

        // Новый access token возвращаем в body (SPA будет слать Bearer)
        return Results.Ok(new { accessToken = refreshResult.Value.AccessToken });
    }

    private static CookieOptions BuildRefreshCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/api/token/refresh"
        };
    }
}