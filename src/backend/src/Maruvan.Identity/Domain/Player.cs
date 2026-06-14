using System;
using System.Collections.Generic;
using Maruvan.SharedKernel.Domain;

namespace Maruvan.Identity.Domain
{
    public sealed class Player : AggregateRoot
    {
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string DisplayName { get; private set; } = string.Empty;
        public string AvatarUrl { get; private set; } = string.Empty;
        public PlayerRole Role { get; private set; } = PlayerRole.Standard;
        public AccountStatus Status { get; private set; } = AccountStatus.Active;
        public string Region { get; private set; } = "IN";
        public DateTime LastLoginAt { get; private set; }
        public bool IsBanned { get; private set; }
        public string? BanReason { get; private set; }
        public string? DeviceId { get; private set; }
        public List<string> LinkedDevices { get; private set; } = [];
        public bool EmailVerified { get; private set; }
        public string? RefreshTokenHash { get; private set; }
        public DateTime? RefreshTokenExpiry { get; private set; }
        public int FailedLoginAttempts { get; private set; }
        public DateTime? LockoutEnd { get; private set; }

        private Player() { }

        public static Player Create(string username, string email, string passwordHash,
            string displayName, string region = "IN")
        {
            var player = new Player
            {
                Id = Guid.NewGuid(),
                Username = username.ToLowerInvariant().Trim(),
                Email = email.ToLowerInvariant().Trim(),
                PasswordHash = passwordHash,
                DisplayName = displayName,
                Region = region,
                CreatedAt = DateTime.UtcNow
            };

            player.RaiseDomainEvent(new PlayerCreatedEvent(player.Id, player.Username, player.Email));
            return player;
        }

        public Result UpdateDisplayName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName) || newName.Length > 32)
                return Result.Failure("Display name must be 1-32 characters");

            DisplayName = newName.Trim();
            IncrementVersion();
            return Result.Success();
        }

        public void RecordLogin(string? deviceId = null)
        {
            LastLoginAt = DateTime.UtcNow;
            FailedLoginAttempts = 0;
            if (deviceId != null && !LinkedDevices.Contains(deviceId))
                LinkedDevices.Add(deviceId);
            IncrementVersion();
        }

        public void RecordFailedLogin()
        {
            FailedLoginAttempts++;
            if (FailedLoginAttempts >= 5)
                LockoutEnd = DateTime.UtcNow.AddMinutes(15);
            IncrementVersion();
        }

        public bool IsLockedOut() => LockoutEnd.HasValue && LockoutEnd > DateTime.UtcNow;

        public void SetRefreshToken(string tokenHash, DateTime expiry)
        {
            RefreshTokenHash = tokenHash;
            RefreshTokenExpiry = expiry;
            IncrementVersion();
        }

        public void RevokeRefreshToken()
        {
            RefreshTokenHash = null;
            RefreshTokenExpiry = null;
            IncrementVersion();
        }

        public void VerifyEmail()
        {
            EmailVerified = true;
            IncrementVersion();
            RaiseDomainEvent(new PlayerEmailVerifiedEvent(Id));
        }

        public Result Ban(string reason)
        {
            if (Role == PlayerRole.Admin)
                return Result.Failure("Cannot ban administrators");
            IsBanned = true;
            BanReason = reason;
            Status = AccountStatus.Suspended;
            IncrementVersion();
            RaiseDomainEvent(new PlayerBannedEvent(Id, reason));
            return Result.Success();
        }
    }

    public enum PlayerRole { Standard, Premium, Moderator, Admin }
    public enum AccountStatus { Active, Suspended, Deleted }

    public record PlayerCreatedEvent(Guid PlayerId, string Username, string Email) : DomainEvent
    {
        public override string EventType => "player.created";
    }

    public record PlayerEmailVerifiedEvent(Guid PlayerId) : DomainEvent
    {
        public override string EventType => "player.email_verified";
    }

    public record PlayerBannedEvent(Guid PlayerId, string Reason) : DomainEvent
    {
        public override string EventType => "player.banned";
    }
}
