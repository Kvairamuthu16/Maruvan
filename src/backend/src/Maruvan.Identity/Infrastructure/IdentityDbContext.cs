using Microsoft.EntityFrameworkCore;
using Maruvan.Identity.Domain;

namespace Maruvan.Identity.Infrastructure
{
    public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
    {
        public DbSet<Player> Players => Set<Player>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("identity");

            modelBuilder.Entity<Player>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Username).HasMaxLength(20).IsRequired();
                e.Property(x => x.Email).HasMaxLength(256).IsRequired();
                e.Property(x => x.DisplayName).HasMaxLength(32).IsRequired();
                e.Property(x => x.PasswordHash).IsRequired();
                e.Property(x => x.Region).HasMaxLength(5).HasDefaultValue("IN");
                e.Property(x => x.Role).HasConversion<string>();
                e.Property(x => x.Status).HasConversion<string>();
                e.Property(x => x.LinkedDevices)
                    .HasConversion(
                        v => string.Join(',', v),
                        v => new System.Collections.Generic.List<string>(v.Split(',', System.StringSplitOptions.RemoveEmptyEntries)));

                e.HasIndex(x => x.Username).IsUnique();
                e.HasIndex(x => x.Email).IsUnique();
                e.HasIndex(x => x.DeviceId);

                e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
                e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");
            });

            base.OnModelCreating(modelBuilder);
        }
    }

    public interface IPlayerRepository
    {
        Task<Player?> FindByIdAsync(Guid id, CancellationToken ct = default);
        Task<Player?> FindByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken ct = default);
        Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default);
        Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
        Task AddAsync(Player player, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }

    public sealed class PlayerRepository(IdentityDbContext context) : IPlayerRepository
    {
        public async Task<Player?> FindByIdAsync(Guid id, CancellationToken ct = default) =>
            await context.Players.FindAsync([id], ct);

        public async Task<Player?> FindByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken ct = default)
        {
            string normalized = usernameOrEmail.ToLowerInvariant().Trim();
            return await context.Players
                .FirstOrDefaultAsync(p => p.Username == normalized || p.Email == normalized, ct);
        }

        public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default)
        {
            string normalized = username.ToLowerInvariant().Trim();
            return await context.Players.AnyAsync(p => p.Username == normalized, ct);
        }

        public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        {
            string normalized = email.ToLowerInvariant().Trim();
            return await context.Players.AnyAsync(p => p.Email == normalized, ct);
        }

        public async Task AddAsync(Player player, CancellationToken ct = default) =>
            await context.Players.AddAsync(player, ct);

        public async Task SaveChangesAsync(CancellationToken ct = default) =>
            await context.SaveChangesAsync(ct);
    }

    public interface ITokenService
    {
        Task<(string AccessToken, string RefreshToken)> GenerateTokenPairAsync(Player player);
        Task<bool> ValidateRefreshTokenAsync(string refreshToken, Guid playerId);
    }

    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }

    public interface IEmailService
    {
        Task SendVerificationEmailAsync(string email, string username);
        Task SendPasswordResetEmailAsync(string email, string resetToken);
    }

    public interface IAuditLogger
    {
        Task LogAsync(string action, Guid? playerId, string? detail = null);
    }
}
