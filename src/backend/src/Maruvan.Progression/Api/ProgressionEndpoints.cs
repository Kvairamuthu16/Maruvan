using System.Security.Claims;
using Maruvan.Progression.Domain;
using Maruvan.Progression.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Maruvan.Progression.Api;

public static class ProgressionEndpoints
{
    public static WebApplication MapProgressionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/progression")
                       .WithTags("Progression")
                       .RequireAuthorization();

        group.MapGet("/", GetProgressionAsync).WithName("GetProgression");
        group.MapPost("/xp", GainXpAsync).WithName("GainXP");
        group.MapPost("/unlock-form", UnlockFormAsync).WithName("UnlockForm");
        group.MapPost("/complete-quest", CompleteQuestAsync).WithName("CompleteQuest");
        group.MapPost("/location", UpdateLocationAsync).WithName("UpdateLocation");

        return app;
    }

    private static async Task<IResult> GetProgressionAsync(
        ClaimsPrincipal user, ProgressionDbContext db)
    {
        var playerId = GetPlayerId(user);
        var p = await db.Progressions.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.PlayerId == playerId);

        if (p is null) return Results.NotFound();

        return Results.Ok(new
        {
            p.PlayerId,
            p.Level,
            p.CurrentXP,
            p.XPToNextLevel,
            p.SkillPoints,
            p.FormMasteryTokens,
            p.DharmaPoints,
            p.Currency,
            p.PremiumCurrency,
            p.CurrentHealth,
            p.MaxHealth,
            p.LastRegion,
            p.SaveVersion,
            p.Version,
            UnlockedForms = p.UnlockedForms.ToArray(),
            UnlockedSkills = p.UnlockedSkills.ToArray(),
            CompletedQuests = p.CompletedQuests.ToArray(),
            DiscoveredLocations = p.DiscoveredLocations.ToArray(),
            FormMasteryLevels = p.FormMasteryLevels
        });
    }

    private static async Task<IResult> GainXpAsync(
        GainXpRequest req, ClaimsPrincipal user, ProgressionDbContext db)
    {
        var playerId = GetPlayerId(user);
        var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
        if (p is null) return Results.NotFound();

        var prevLevel = p.Level;
        var result = p.GainXP(req.Amount);
        if (!result.IsSuccess) return Results.BadRequest(new { error = result.Error });

        db.Progressions.Update(p);
        await db.SaveChangesAsync();

        return Results.Ok(new
        {
            message = p.Level > prevLevel
                ? $"Level up! Now level {p.Level}! ஆர்ப்பரிக்கிறேன்!"
                : "XP gained",
            p.Level,
            p.CurrentXP,
            p.XPToNextLevel,
            leveledUp = p.Level > prevLevel,
            p.SkillPoints
        });
    }

    private static async Task<IResult> UnlockFormAsync(
        UnlockFormRequest req, ClaimsPrincipal user, ProgressionDbContext db)
    {
        var validForms = new HashSet<string>
        {
            "Eagle", "Tiger", "Snake", "Monkey", "Wolf", "Elephant",
            "Yali", "Garuda", "NagaGuardian", "ShadowPeacock"
        };

        if (!validForms.Contains(req.FormId))
            return Results.BadRequest(new { error = $"Unknown form: {req.FormId}" });

        var playerId = GetPlayerId(user);
        var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
        if (p is null) return Results.NotFound();

        var result = p.UnlockForm(req.FormId);
        if (!result.IsSuccess) return Results.BadRequest(new { error = result.Error });

        p.GainXP(500f);
        db.Progressions.Update(p);
        await db.SaveChangesAsync();

        return Results.Ok(new
        {
            message = $"{req.FormId} form unlocked! ({TamilName(req.FormId)})",
            formId = req.FormId,
            tamilName = TamilName(req.FormId),
            bonusXP = 500,
            unlockedForms = p.UnlockedForms.ToArray()
        });
    }

    private static async Task<IResult> CompleteQuestAsync(
        CompleteQuestRequest req, ClaimsPrincipal user, ProgressionDbContext db)
    {
        var playerId = GetPlayerId(user);
        var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
        if (p is null) return Results.NotFound();

        if (p.CompletedQuests.Contains(req.QuestId))
            return Results.BadRequest(new { error = "Quest already completed" });

        p.CompleteQuest(req.QuestId, req.XpReward, req.CurrencyReward, req.DharmaChange);
        db.Progressions.Update(p);
        await db.SaveChangesAsync();

        return Results.Ok(new
        {
            message = $"Quest '{req.QuestName}' completed! தர்ம புள்ளிகள்: {p.DharmaPoints}",
            p.DharmaPoints,
            p.Currency,
            totalCompleted = p.CompletedQuests.Count
        });
    }

    private static async Task<IResult> UpdateLocationAsync(
        UpdateLocationRequest req, ClaimsPrincipal user, ProgressionDbContext db)
    {
        var playerId = GetPlayerId(user);
        var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
        if (p is null) return Results.NotFound();

        p.UpdateLocation(req.Region, req.CurrentHealth);
        db.Progressions.Update(p);
        await db.SaveChangesAsync();

        return Results.Ok(new { p.LastRegion, p.CurrentHealth });
    }

    private static Guid GetPlayerId(ClaimsPrincipal user) =>
        Guid.Parse(user.FindFirst("sub")?.Value
                   ?? user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                   ?? throw new InvalidOperationException("No subject claim"));

    private static string TamilName(string formId) => formId switch
    {
        "Eagle"         => "சியேன ரூபம்",
        "Tiger"         => "புலி ரூபம்",
        "Snake"         => "நாக ரூபம்",
        "Monkey"        => "கபி ரூபம்",
        "Wolf"          => "ஊதை ரூபம்",
        "Elephant"      => "யானை ரூபம்",
        "Yali"          => "யாளி",
        "Garuda"        => "கருடன்",
        "NagaGuardian"  => "நாக காவலன்",
        "ShadowPeacock" => "நிழல் மயில்",
        _               => formId
    };
}

public sealed record GainXpRequest(float Amount, string Source = "unknown");
public sealed record UnlockFormRequest(string FormId);
public sealed record CompleteQuestRequest(string QuestId, string QuestName,
    int XpReward = 500, int CurrencyReward = 100, int DharmaChange = 10);
public sealed record UpdateLocationRequest(string Region, float CurrentHealth);
