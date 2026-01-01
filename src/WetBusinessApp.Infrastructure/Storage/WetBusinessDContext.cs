using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WetBusinessApp.Infrastructure.Storage.Configuration;
using WetBusinessApp.Infrastructure.Storage.Entity;

namespace WetBusinessApp.Infrastructure.DB
{
    public class WetBusinessDContext: DbContext
    {
        private readonly IConfiguration _configuration;
        public virtual DbSet<UserEntity> Users { get; set; }

        public WetBusinessDContext(IConfiguration configuration)
        {
            _configuration = configuration;
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = _configuration.GetConnectionString("WetBusinessDatabase");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("ConnectionStrings:WetBusinessDatabase не задан");

            // Позволяет хранить пароль отдельно в .env/ENV (DB_PASSWORD)
            // Пример в appsettings: Password={DB_PASSWORD}
            var dbPassword = _configuration["DB_PASSWORD"];
            if (!string.IsNullOrWhiteSpace(dbPassword))
            {
                connectionString = connectionString.Replace("{DB_PASSWORD}", dbPassword);
            }

            optionsBuilder.UseNpgsql(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
