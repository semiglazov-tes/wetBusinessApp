using WetBusinessApp.Domain.Entities;
using WetBusinessApp.Infrastructure.Storage.Entity;

namespace WetBusinessApp.Infrastructure.Storage.Mapping;

public static  class Mapper
{
    public static UserEntity UserToUserEntity(this User user)
    {
        var entity = UserEntity.Create(user.Id, user.UserName, user.UserEmail, user.PasswordHash);
        entity.RefreshTokenHash = user.RefreshTokenHash;
        entity.RefreshTokenExpiryTime = user.RefreshTokenExpiryTime;
        return entity;
    }
    
    public static User UserEntityToUser(this UserEntity? userEntity)
    {
        return User.Create(
            userEntity.Id,
            userEntity.UserName,
            userEntity.UserEmail,
            userEntity.PasswordHash,
            userEntity.RefreshTokenHash,
            userEntity.RefreshTokenExpiryTime);
    }
}