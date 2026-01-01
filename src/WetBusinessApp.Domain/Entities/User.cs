
namespace WetBusinessApp.Domain.Entities
{
    public class User
    {
        public Guid Id { get; }
        public string UserName { get; }
        public string UserEmail { get; }
        public string PasswordHash { get; }
        // В проде refresh-токен хранить в БД в открытом виде нельзя — храним только хэш.
        public string? RefreshTokenHash { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        private User(
            Guid id,
            string userName,
            string userEmail,
            string passHash,
            string? refreshTokenHash = null,
            DateTime? refreshTokenExpiryTime = null)
        {
            Id = id;
            UserName = userName;
            UserEmail = userEmail;
            PasswordHash = passHash;
            RefreshTokenHash = refreshTokenHash;
            RefreshTokenExpiryTime = refreshTokenExpiryTime;
        }
        public static User Create(
            Guid id,
            string userName,
            string userEmail,
            string passwordHash,
            string? refreshTokenHash = null,
            DateTime? refreshTokenExpiryTime = null)
        {
            return new User(id, userName, userEmail, passwordHash, refreshTokenHash, refreshTokenExpiryTime);
        }

    }
}
