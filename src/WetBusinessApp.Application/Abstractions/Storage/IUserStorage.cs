using WetBusinessApp.Domain.Entities;
using WetBusinessApp.Domain;

namespace WetBusinessApp.Application.Abstractions.Storage;

public interface IUserStorage
{
     Task<Result> Create(User user);
     
     Task<Result<User>> GetByUserName(string userName);

     Task<Result<User>> GetByRefreshTokenHash(string refreshTokenHash);

     Task<Result> UpdateRefreshTokenData(Guid userId, string refreshTokenHash, DateTime refreshTokenExpiryTime);

     Task<Result> RevokeRefreshTokenByHash(string refreshTokenHash);

     Task<List<User>> GetAllUser();
}
