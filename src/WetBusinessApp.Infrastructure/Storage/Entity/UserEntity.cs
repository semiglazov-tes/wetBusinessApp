using System.ComponentModel.DataAnnotations.Schema;

namespace WetBusinessApp.Infrastructure.Storage.Entity
{
    [Table("Users")]
    public class UserEntity
    {
        [Column("Id")]
        public Guid Id { get; private set; }

        [Column("Name")]
        public string UserName { get; private set; } = null!;

        [Column("Email")]
        public string UserEmail { get; private set; } = null!;

        [Column("Password")]
        public string PasswordHash { get; private set; } = null!;
        
        [Column("RefreshTokenHash")]
        public string? RefreshTokenHash { get; set; }
        
        [Column("RefreshTokenExpiryTime")]
        public DateTime? RefreshTokenExpiryTime { get; set; }
        
        // EF Core
        private UserEntity() { }

        public static UserEntity Create(Guid id, string userName, string userEmail, string passwordHash)
        {
            return new UserEntity
            {
                Id = id,
                UserName = userName,
                UserEmail = userEmail,
                PasswordHash = passwordHash
            };
        }
    }
}
