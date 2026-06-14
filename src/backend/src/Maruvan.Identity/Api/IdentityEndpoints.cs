using MediatR;
using Microsoft.AspNetCore.Mvc;
using Maruvan.Identity.Application.Commands;

namespace Maruvan.Identity.Api
{
    public static class IdentityEndpoints
    {
        public static WebApplication MapIdentityEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/v1/auth")
                           .WithTags("Authentication")
                           .WithOpenApi();

            group.MapPost("/register", RegisterAsync)
                 .WithName("Register")
                 .AllowAnonymous();

            group.MapPost("/login", LoginAsync)
                 .WithName("Login")
                 .AllowAnonymous();

            group.MapPost("/refresh", RefreshTokenAsync)
                 .WithName("RefreshToken")
                 .AllowAnonymous();

            group.MapPost("/logout", LogoutAsync)
                 .WithName("Logout")
                 .RequireAuthorization();

            group.MapGet("/me", GetCurrentPlayerAsync)
                 .WithName("GetCurrentPlayer")
                 .RequireAuthorization();

            return app;
        }

        private static async Task<IResult> RegisterAsync(
            [FromBody] RegisterPlayerCommand command,
            IMediator mediator,
            CancellationToken ct)
        {
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Created("/api/v1/auth/me", result.Value)
                : Results.BadRequest(new { errors = result.Errors, error = result.Error });
        }

        private static async Task<IResult> LoginAsync(
            [FromBody] LoginCommand command,
            IMediator mediator,
            CancellationToken ct)
        {
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Unauthorized();
        }

        private static async Task<IResult> RefreshTokenAsync(
            [FromBody] RefreshTokenCommand command,
            IMediator mediator,
            CancellationToken ct)
        {
            var result = await mediator.Send(command, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.Unauthorized();
        }

        private static IResult LogoutAsync() => Results.Ok();

        private static IResult GetCurrentPlayerAsync(HttpContext context)
        {
            var playerId = context.User.FindFirst("sub")?.Value;
            return playerId is not null
                ? Results.Ok(new { PlayerId = playerId })
                : Results.Unauthorized();
        }
    }

    public sealed record RefreshTokenCommand(string RefreshToken, Guid PlayerId)
        : IRequest<SharedKernel.Domain.Result<LoginResponse>>;
}
