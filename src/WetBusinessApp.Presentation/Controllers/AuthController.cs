using Microsoft.AspNetCore.Mvc;
using WetBusinessApp.Application.Abstractions.Auth;
using WetBusinessApp.Application.Services;
using WetBusinessApp.Application.Security;
using WetBusinessApp.Presentation.Contracts.Login;
using WetBusinessApp.Presentation.Contracts.Register;

namespace WetBusinessApp.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IRegistrationUseCase _registrationUseCase;
        private readonly ILoginUseCase _loginUseCase;
        private readonly UserService _userService;

        public AuthController(
            IRegistrationUseCase registrationUseCase,
            ILoginUseCase loginUseCase,
            UserService userService)
        {
            _registrationUseCase = registrationUseCase;
            _loginUseCase = loginUseCase;
            _userService = userService;
        }
        
        [HttpPost("register")]
        public async Task<IResult> Register([FromBody] RegisterRequest request)
        {
            var registerResult = await _registrationUseCase.ExecuteAsync(request.UserName, request.UserEmail, request.Password);
            if (registerResult.IsSuccess)
            {
                return Results.Ok();
            }
            return Results.BadRequest(registerResult.Error);
        }

        [HttpPost("login")]
        public async Task<IResult> Login([FromBody] LoginRequest request)
        {
            var loginResult = await _loginUseCase.ExecuteAsync(request.UserName, request.Password);
            if (loginResult.IsSuccess)
            {
                var accessToken = loginResult.Value.AccessToken;
                var refreshToken = loginResult.Value.RefreshToken;

                // Access token отдаём в body (SPA будет класть в память и слать Authorization: Bearer).
                // Refresh token храним в HttpOnly cookie.
                Response.Cookies.Append("refreshToken", refreshToken, BuildRefreshCookieOptions());

                return Results.Ok(new { accessToken });
            }
            
            return Results.BadRequest(loginResult.Error);
        }

        [HttpPost("logout")]
        public async Task<IResult> Logout()
        {
            if (Request.Cookies.TryGetValue("refreshToken", out var refreshToken))
            {
                var refreshHash = RefreshTokenHasher.Hash(refreshToken);
                await _userService.RevokeRefreshTokenByHash(refreshHash);
            }

            Response.Cookies.Delete("refreshToken", BuildRefreshCookieOptions());
            return Results.Ok();
        }

        private static CookieOptions BuildRefreshCookieOptions()
        {
            // Для app.myTestCompany.com <-> api.myTestCompany.com обычно достаточно Lax.
            // Если окажется, что в браузере cookie не уходит на fetch, тогда переключить на SameSite=None.
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/api/token/refresh"
            };
        }
    }
}
