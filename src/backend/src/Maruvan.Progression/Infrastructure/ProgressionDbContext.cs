using System.Text.Json;
using Maruvan.Progression.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Maruvan.Progression.Infrastructure;

public sealed class ProgressionDbContext(DbContextOptions<ProgressionDbContext> options) : DbContext(options)
{
    public DbSet<PlayerProgression> Progressions => Set<PlayerProgression>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("progression");

        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        // ── Value converters ────────────────────────────────────────────────
        var hashSetConv = new ValueConverter<HashSet<string>, string>(
            v => JsonSerializer.Serialize(v, json),
            v => JsonSerializer.Deserialize<HashSet<string>>(v, json) ?? new HashSet<string>());

        var dictIntConv = new ValueConverter<Dictionary<string, int>, string>(
            v => JsonSerializer.Serialize(v, json),
            v => JsonSerializer.Deserialize<Dictionary<string, int>>(v, json) ?? new Dictionary<string, int>());

        var dictBoolConv = new ValueConverter<Dictionary<string, bool>, string>(
            v => JsonSerializer.Serialize(v, json),
            v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v, json) ?? new Dictionary<string, bool>());

        // ── Value comparers (detect in-place mutations to collections) ──────
        var setComparer = new ValueComparer<HashSet<string>>(
            (a, b) => a == null && b == null || (a != null && b != null && a.SetEquals(b)),
            c => c.Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())),
            c => new HashSet<string>(c));

        var dictIntComparer = new ValueComparer<Dictionary<string, int>>(
            (a, b) => a == null && b == null || (a != null && b != null &&
                      a.Count == b.Count && a.All(kv => b.ContainsKey(kv.Key) && b[kv.Key] == kv.Value)),
            c => c.Aggregate(0, (h, kv) => HashCode.Combine(h, kv.Key.GetHashCode(), kv.Value.GetHashCode())),
            c => new Dictionary<string, int>(c));

        var dictBoolComparer = new ValueComparer<Dictionary<string, bool>>(
            (a, b) => a == null && b == null || (a != null && b != null &&
                      a.Count == b.Count && a.All(kv => b.ContainsKey(kv.Key) && b[kv.Key] == kv.Value)),
            c => c.Aggregate(0, (h, kv) => HashCode.Combine(h, kv.Key.GetHashCode(), kv.Value.GetHashCode())),
            c => new Dictionary<string, bool>(c));

        modelBuilder.Entity<PlayerProgression>(e =>
        {
            e.HasKey(x => x.Id);
            e.Ignore(x => x.DomainEvents);

            e.Property(x => x.PlayerId).IsRequired();
            e.HasIndex(x => x.PlayerId).IsUnique();

            e.Property(x => x.Level);
            e.Property(x => x.CurrentXP).HasColumnType("real");
            e.Property(x => x.XPToNextLevel).HasColumnType("real");
            e.Property(x => x.SkillPoints);
            e.Property(x => x.FormMasteryTokens);
            e.Property(x => x.DharmaPoints);
            e.Property(x => x.CurrentHealth).HasColumnType("real");
            e.Property(x => x.MaxHealth).HasColumnType("real");
            e.Property(x => x.Currency);
            e.Property(x => x.PremiumCurrency);
            e.Property(x => x.LastRegion).HasMaxLength(50);
            e.Property(x => x.SaveVersion).HasMaxLength(20);
            e.Property(x => x.Version);
            e.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()");
            e.Property(x => x.UpdatedAt).HasDefaultValueSql("NOW()");

            e.Property(x => x.UnlockedForms)
             .HasConversion(hashSetConv, setComparer).HasColumnType("text");

            e.Property(x => x.UnlockedSkills)
             .HasConversion(hashSetConv, setComparer).HasColumnType("text");

            e.Property(x => x.CompletedQuests)
             .HasConversion(hashSetConv, setComparer).HasColumnType("text");

            e.Property(x => x.CollectedArtifacts)
             .HasConversion(hashSetConv, setComparer).HasColumnType("text");

            e.Property(x => x.DiscoveredLocations)
             .HasConversion(hashSetConv, setComparer).HasColumnType("text");

            e.Property(x => x.FormMasteryLevels)
             .HasConversion(dictIntConv, dictIntComparer).HasColumnType("text");

            e.Property(x => x.StoryFlags)
             .HasConversion(dictBoolConv, dictBoolComparer).HasColumnType("text");
        });
    }
}
