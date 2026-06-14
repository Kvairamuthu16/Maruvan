using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using Maruvan.Identity.Domain;
using Maruvan.Identity.Infrastructure;
using Maruvan.SharedKernel.Domain;

namespace Maruvan.Identity.Application.Commands
{
    public sealed record RegisterPlayerCommand(
        string Username,
        string Email,
        string Password,
        string DisplayName,
        string Region
    ) : IRequest<Result<RegisterPlayerResponse>>;

    public sealed record RegisterPlayerResponse(
        Guid PlayerId,
        string AccessToken,
        string RefreshToken,
        string Username,
        string DisplayName
    );

    public sealed class RegisterPlayerCommandValidator : AbstractValidator<RegisterPlayerCommand>
    {
        public RegisterPlayerCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required")
                .MinimumLength(3).MaximumLength(20)
                .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers, and underscores");

            RuleFor(x => x.Email)
                .NotEmpty().EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8).WithMessage("Password must be at least 8 characters")
                .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter")
                .Matches("[0-9]").WithMessage("Password must contain a number");

            RuleFor(x => x.DisplayName)
                .NotEmpty().MaximumLength(32);
        }
    }

    public sealed class RegisterPlayerCommandHandler(
        IPlayerRepository playerRepository,
        ITokenService tokenService,
        IPasswordHasher passwordHasher,
        IEmailService emailService)
        : IRequestHandler<RegisterPlayerCommand, Result<RegisterPlayerResponse>>
    {
        public async Task<Result<RegisterPlayerResponse>> Handle(
            RegisterPlayerCommand request,
            CancellationToken cancellationToken)
        {
            if (await playerRepository.ExistsByUsernameAsync(request.Username, cancellationToken))
                return Result<RegisterPlayerResponse>.Failure("Username already taken");

            if (await playerRepository.ExistsByEmailAsync(request.Email, cancellationToken))
                return Result<RegisterPlayerResponse>.Failure("Email already registered");

            string passwordHash = passwordHasher.Hash(request.Password);

            var player = Player.Create(
                request.Username,
                request.Email,
                passwordHash,
                request.DisplayName,
                request.Region
            );

            await playerRepository.AddAsync(player, cancellationToken);
            await playerRepository.SaveChangesAsync(cancellationToken);

            var (accessToken, refreshToken) = await tokenService.GenerateTokenPairAsync(player);

            await emailService.SendVerificationEmailAsync(player.Email, player.Username);

            return Result<RegisterPlayerResponse>.Success(new RegisterPlayerResponse(
                player.Id,
                accessToken,
                refreshToken,
                player.Username,
                player.DisplayName
            ));
        }
    }
}
