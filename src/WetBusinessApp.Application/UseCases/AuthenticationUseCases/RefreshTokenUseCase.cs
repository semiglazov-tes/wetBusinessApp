using WetBusinessApp.Application.Abstractions.Auth;
using WetBusinessApp.Application.DTO;
using WetBusinessApp.Application.Services;
using WetBusinessApp.Application.Security;
using WetBusinessApp.Domain;

namespace WetBusinessApp.Application.UseCases.AuthenticationUseCases;

public class RefreshTokenUseCase:IRefreshTokenUseCase
{
    private readonly UserService _userService; 
    private readonly TokenService _tokenService;
    
    public RefreshTokenUseCase(UserService userService, TokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }
    
    public async Task<Result<AuthDTO>> ExecuteAsync(string refreshToken)
    {
        var refreshTokenHash = RefreshTokenHasher.Hash(refreshToken);
        var getUserResult = await _userService.GetUserByRefreshTokenHash(refreshTokenHash);
        if (!getUserResult.IsSuccess) return Result<AuthDTO>.Fail(getUserResult.Error);

        var user = getUserResult.Value;
        if (user.RefreshTokenExpiryTime == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return Result<AuthDTO>.Fail("refresh токен просрочен");
        
        var getRefreshTokenResult = await _tokenService.GetAccessAndRefreshToken(getUserResult.Value);
        if (!getRefreshTokenResult.IsSuccess) return Result<AuthDTO>.Fail(getRefreshTokenResult.Error);
        
        var refreshResult = Result<AuthDTO>.Ok(getRefreshTokenResult.Value);
        return refreshResult;
    }
}