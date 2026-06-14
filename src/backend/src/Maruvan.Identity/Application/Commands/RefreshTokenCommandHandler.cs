using MediatR;
using Maruvan.Identity.Api;
using Maruvan.Identity.Infrastructure;
using Maruvan.SharedKernel.Domain;

namespace Maruvan.Identity.Application.Commands;

public sealed class RefreshTokenCommandHandler(
    IPlayerRepository playerRepository,
    ITokenService tokenService,
    IPasswordHasher passwordHasher)
    : IRequestHandler<RefreshTokenCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        var player = await playerRepository.FindByIdAsync(request.PlayerId, cancellationToken);
        if (player is null)
            return Result<LoginResponse>.Failure("Player not found");

        if (!await tokenService.ValidateRefreshTokenAsync(request.RefreshToken, request.PlayerId))
            return Result<LoginResponse>.Failure("Invalid or expired refresh token");

        var (accessToken, newRefreshToken) = await tokenService.GenerateTokenPairAsync(player);
        player.SetRefreshToken(passwordHasher.Hash(newRefreshToken), DateTime.UtcNow.AddDays(30));
        await playerRepository.SaveChangesAsync(cancellationToken);

        return Result<LoginResponse>.Success(new LoginResponse(
            player.Id, accessToken, newRefreshToken, player.Username,
            player.DisplayName, DateTime.UtcNow.AddHours(1)));
    }
}
