using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Maruvan.Identity.Domain;
using Maruvan.Identity.Infrastructure;
using Maruvan.SharedKernel.Domain;

namespace Maruvan.Identity.Application.Commands
{
    public sealed record LoginCommand(
        string UsernameOrEmail,
        string Password,
        string? DeviceId = null
    ) : IRequest<Result<LoginResponse>>;

    public sealed record LoginResponse(
        Guid PlayerId,
        string AccessToken,
        string RefreshToken,
        string Username,
        string DisplayName,
        DateTime ExpiresAt
    );

    public sealed class LoginCommandHandler(
        IPlayerRepository playerRepository,
        ITokenService tokenService,
        IPasswordHasher passwordHasher,
        IAuditLogger auditLogger)
        : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        public async Task<Result<LoginResponse>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            var player = await playerRepository.FindByUsernameOrEmailAsync(
                request.UsernameOrEmail, cancellationToken);

            if (player is null)
            {
                await auditLogger.LogAsync("login_failed", null, "user_not_found");
                return Result<LoginResponse>.Failure("Invalid credentials");
            }

            if (player.IsLockedOut())
                return Result<LoginResponse>.Failure("Account temporarily locked. Try again later.");

            if (player.IsBanned)
                return Result<LoginResponse>.Failure($"Account suspended: {player.BanReason}");

            if (!passwordHasher.Verify(request.Password, player.PasswordHash))
            {
                player.RecordFailedLogin();
                await playerRepository.SaveChangesAsync(cancellationToken);
                await auditLogger.LogAsync("login_failed", player.Id, "invalid_password");
                return Result<LoginResponse>.Failure("Invalid credentials");
            }

            player.RecordLogin(request.DeviceId);
            var (accessToken, refreshToken) = await tokenService.GenerateTokenPairAsync(player);

            string refreshHash = passwordHasher.Hash(refreshToken);
            player.SetRefreshToken(refreshHash, DateTime.UtcNow.AddDays(30));

            await playerRepository.SaveChangesAsync(cancellationToken);
            await auditLogger.LogAsync("login_success", player.Id);

            return Result<LoginResponse>.Success(new LoginResponse(
                player.Id,
                accessToken,
                refreshToken,
                player.Username,
                player.DisplayName,
                DateTime.UtcNow.AddHours(1)
            ));
        }
    }
}
