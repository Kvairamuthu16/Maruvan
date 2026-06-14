namespace Maruvan.Identity.Infrastructure;

public sealed class AuditLogger(ILogger<AuditLogger> logger) : IAuditLogger
{
    public Task LogAsync(string action, Guid? playerId, string? detail = null)
    {
        logger.LogInformation("[AUDIT] {Action} | PlayerId={PlayerId} | Detail={Detail}",
            action, playerId?.ToString() ?? "anonymous", detail ?? "-");
        return Task.CompletedTask;
    }
}
