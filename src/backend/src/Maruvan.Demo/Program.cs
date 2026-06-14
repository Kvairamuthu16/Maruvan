using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

// ============================================================
// MARUVAN: Shadow of the Siddhars — Backend Demo
// Self-contained, no external dependencies required.
// In-memory database, no Redis/PostgreSQL needed.
// ============================================================

var builder = WebApplication.CreateBuilder(args);

const string JwtKey = "maruvan-demo-secret-key-32chars-min!";
const string JwtIssuer = "https://api.maruvan.game";
const string JwtAudience = "maruvan-client";

// --- In-Memory EF Core ---
builder.Services.AddDbContext<DemoDb>(opt => opt.UseInMemoryDatabase("MaruvanDemo"));

// Prevent ASP.NET Core from remapping "sub" → ClaimTypes.NameIdentifier
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

// Helper: resolve player ID from JWT regardless of claim mapping
static Guid GetPlayerId(ClaimsPrincipal user) =>
    Guid.Parse(user.FindFirst("sub")?.Value
               ?? user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
               ?? throw new InvalidOperationException("No subject claim in token"));

// --- JWT Auth ---
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey)),
            ValidateIssuer = true, ValidIssuer = JwtIssuer,
            ValidateAudience = true, ValidAudience = JwtAudience,
            ValidateLifetime = true, ClockSkew = TimeSpan.FromSeconds(30)
        };
    });
builder.Services.AddAuthorization();

// --- Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Maruvan: Shadow of the Siddhars — API Demo",
        Version = "v1",
        Description = "Live backend demo. In-memory database. Data resets on restart."
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization", Type = SecuritySchemeType.Http,
        Scheme = "bearer", BearerFormat = "JWT", In = ParameterLocation.Header,
        Description = "Paste your JWT token here (obtained from /api/auth/login)"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// Seed demo data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DemoDb>();
    db.Database.EnsureCreated();
    SeedDemoData(db);
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Maruvan API Demo v1");
    c.RoutePrefix = "";
    c.DocumentTitle = "Maruvan API — Shadow of the Siddhars";
});

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// ============================================================
// AUTH ENDPOINTS
// ============================================================

var auth = app.MapGroup("/api/auth").WithTags("Authentication");

auth.MapPost("/register", async (RegisterRequest req, DemoDb db) =>
{
    if (await db.Players.AnyAsync(p => p.Username == req.Username.ToLower()))
        return Results.BadRequest(new { error = "Username already taken" });

    if (await db.Players.AnyAsync(p => p.Email == req.Email.ToLower()))
        return Results.BadRequest(new { error = "Email already registered" });

    var player = new Player
    {
        Id = Guid.NewGuid(),
        Username = req.Username.ToLower().Trim(),
        Email = req.Email.ToLower().Trim(),
        DisplayName = req.DisplayName,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
        Region = req.Region ?? "IN",
        CreatedAt = DateTime.UtcNow
    };

    var progression = new PlayerProgression
    {
        Id = Guid.NewGuid(),
        PlayerId = player.Id,
        Level = 1,
        CurrentXP = 0,
        DharmaPoints = 0,
        UnlockedForms = "Human",
        Currency = 500,
        LastRegion = "chennai"
    };

    db.Players.Add(player);
    db.Progressions.Add(progression);
    await db.SaveChangesAsync();

    var token = GenerateToken(player);
    return Results.Created("/api/auth/me", new
    {
        playerId = player.Id,
        username = player.Username,
        displayName = player.DisplayName,
        accessToken = token,
        message = "Welcome to Maruvan, Maruvargal! வணக்கம்!"
    });
})
.WithName("Register")
.WithSummary("Register a new player account")
.AllowAnonymous();

auth.MapPost("/login", async (LoginRequest req, DemoDb db) =>
{
    var player = await db.Players.FirstOrDefaultAsync(p =>
        p.Username == req.UsernameOrEmail.ToLower() ||
        p.Email == req.UsernameOrEmail.ToLower());

    if (player is null || !BCrypt.Net.BCrypt.Verify(req.Password, player.PasswordHash))
        return Results.Unauthorized();

    player.LastLoginAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        playerId = player.Id,
        username = player.Username,
        displayName = player.DisplayName,
        region = player.Region,
        accessToken = GenerateToken(player),
        expiresAt = DateTime.UtcNow.AddHours(1)
    });
})
.WithName("Login")
.WithSummary("Login and receive JWT token")
.AllowAnonymous();

auth.MapGet("/me", [Authorize] async (ClaimsPrincipal user, DemoDb db) =>
{
    var playerId = GetPlayerId(user);
    var player = await db.Players.FindAsync(playerId);
    if (player is null) return Results.NotFound();

    return Results.Ok(new
    {
        player.Id,
        player.Username,
        player.DisplayName,
        player.Email,
        player.Region,
        player.LastLoginAt
    });
})
.WithName("GetCurrentPlayer")
.WithSummary("Get current authenticated player profile");

// ============================================================
// PROGRESSION ENDPOINTS
// ============================================================

var prog = app.MapGroup("/api/progression").WithTags("Progression").RequireAuthorization();

prog.MapGet("/", async (ClaimsPrincipal user, DemoDb db) =>
{
    var playerId = GetPlayerId(user);
    var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
    if (p is null) return Results.NotFound();

    return Results.Ok(new
    {
        p.Level,
        p.CurrentXP,
        xpToNextLevel = 250f + (p.Level - 1) * 150f,
        p.DharmaPoints,
        p.Currency,
        p.PremiumCurrency,
        p.LastRegion,
        unlockedForms = p.UnlockedForms.Split(','),
        p.SkillPoints,
        completedQuests = p.CompletedQuests?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? []
    });
})
.WithName("GetProgression")
.WithSummary("Get player progression data");

prog.MapPost("/xp", async (GainXPRequest req, ClaimsPrincipal user, DemoDb db) =>
{
    var playerId = GetPlayerId(user);
    var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
    if (p is null) return Results.NotFound();

    p.CurrentXP += req.Amount;
    bool leveledUp = false;
    int newLevel = p.Level;

    float needed = 250f + (p.Level - 1) * 150f;
    while (p.CurrentXP >= needed && p.Level < 50)
    {
        p.CurrentXP -= needed;
        p.Level++;
        p.SkillPoints++;
        leveledUp = true;
        newLevel = p.Level;
        needed = 250f + (p.Level - 1) * 150f;
    }

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = leveledUp ? $"Level up! Now level {newLevel}! ஆர்ப்பரிக்கிறேன்!" : "XP gained",
        level = p.Level,
        currentXP = p.CurrentXP,
        xpToNextLevel = needed,
        leveledUp,
        skillPoints = p.SkillPoints
    });
})
.WithName("GainXP")
.WithSummary("Award XP to player (triggers level-up if threshold crossed)");

prog.MapPost("/unlock-form", async (UnlockFormRequest req, ClaimsPrincipal user, DemoDb db) =>
{
    var validForms = new[] { "Eagle", "Tiger", "Snake", "Monkey", "Wolf", "Elephant",
                              "Yali", "Garuda", "NagaGuardian", "ShadowPeacock" };

    if (!validForms.Contains(req.FormId))
        return Results.BadRequest(new { error = $"Unknown form: {req.FormId}. Valid forms: {string.Join(", ", validForms)}" });

    var playerId = GetPlayerId(user);
    var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
    if (p is null) return Results.NotFound();

    var forms = p.UnlockedForms.Split(',').ToHashSet();
    if (forms.Contains(req.FormId))
        return Results.BadRequest(new { error = $"{req.FormId} form already unlocked" });

    forms.Add(req.FormId);
    p.UnlockedForms = string.Join(',', forms);
    p.CurrentXP += 500; // Bonus XP for form unlock
    await db.SaveChangesAsync();

    string tamilName = req.FormId switch
    {
        "Eagle" => "சியேன ரூபம்",
        "Tiger" => "புலி ரூபம்",
        "Snake" => "நாக ரூபம்",
        "Monkey" => "கபி ரூபம்",
        "Wolf" => "ஊதை ரூபம்",
        "Elephant" => "யானை ரூபம்",
        "Yali" => "யாளி",
        "Garuda" => "கருடன்",
        "NagaGuardian" => "நாக காவலன்",
        "ShadowPeacock" => "நிழல் மயில்",
        _ => req.FormId
    };

    return Results.Ok(new
    {
        message = $"{req.FormId} form unlocked! ({tamilName})",
        unlockedForms = forms.ToArray(),
        bonusXP = 500
    });
})
.WithName("UnlockForm")
.WithSummary("Unlock a shapeshifting form (Eagle, Tiger, Snake, Monkey, Wolf, Elephant, Yali, Garuda, NagaGuardian, ShadowPeacock)");

prog.MapPost("/complete-quest", async (CompleteQuestRequest req, ClaimsPrincipal user, DemoDb db) =>
{
    var playerId = GetPlayerId(user);
    var p = await db.Progressions.FirstOrDefaultAsync(x => x.PlayerId == playerId);
    if (p is null) return Results.NotFound();

    var completed = (p.CompletedQuests ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
    if (completed.Contains(req.QuestId))
        return Results.BadRequest(new { error = "Quest already completed" });

    completed.Add(req.QuestId);
    p.CompletedQuests = string.Join(',', completed);
    p.CurrentXP += req.XPReward;
    p.Currency += req.CurrencyReward;
    p.DharmaPoints += req.DharmaChange;

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = $"Quest '{req.QuestId}' completed! தர்ம புள்ளிகள்: {p.DharmaPoints}",
        xpGained = req.XPReward,
        currencyGained = req.CurrencyReward,
        dharmaPoints = p.DharmaPoints,
        totalCompleted = completed.Count
    });
})
.WithName("CompleteQuest")
.WithSummary("Mark a quest as completed with rewards");

// ============================================================
// WORLD ENDPOINTS
// ============================================================

var world = app.MapGroup("/api/world").WithTags("World");

world.MapGet("/regions", () =>
{
    return Results.Ok(new[]
    {
        new { id = "chennai", name = "Chennai Neo City", tamilName = "சென்னை நியோ நகர்", chapter = 1, status = "unlocked",
              description = "Cyberpunk corporate espionage meets ancient temple undercity." },
        new { id = "madurai", name = "Madurai", tamilName = "மதுரை", chapter = 2, status = "unlocked",
              description = "Living temple city with hidden magical infrastructure." },
        new { id = "thanjavur", name = "Thanjavur", tamilName = "தஞ்சாவூர்", chapter = 3, status = "unlocked",
              description = "Lost Chola technology and ancient weapon caches." },
        new { id = "kodaikanal", name = "Kodaikanal", tamilName = "கொடைக்கானல்", chapter = 4, status = "unlocked",
              description = "Mystical forest refuge and creature sanctuary." },
        new { id = "nilgiris", name = "Nilgiris", tamilName = "நீலகிரி", chapter = 5, status = "locked",
              description = "Enemy-controlled highland strongholds." },
        new { id = "rameswaram", name = "Rameswaram", tamilName = "இராமேஸ்வரம்", chapter = 6, status = "locked",
              description = "Ancient sea gateway to the Siddhar Realm." },
        new { id = "kanyakumari", name = "Kanyakumari", tamilName = "கன்னியாகுமரி", chapter = 7, status = "locked",
              description = "Land's End — final convergence. Where three seas meet." }
    });
})
.WithName("GetRegions")
.WithSummary("Get all game regions")
.AllowAnonymous();

world.MapGet("/forms", () =>
{
    return Results.Ok(new[]
    {
        new { id = "Human",        tamilName = "மனித ரூபம்",    tier = "base",     chapter = 1, stats = new { speed = 5, combat = 5, stealth = 5 } },
        new { id = "Eagle",        tamilName = "சியேன ரூபம்",   tier = "animal",   chapter = 1, stats = new { speed = 9, combat = 3, stealth = 7 } },
        new { id = "Tiger",        tamilName = "புலி ரூபம்",    tier = "animal",   chapter = 6, stats = new { speed = 8, combat = 9, stealth = 6 } },
        new { id = "Snake",        tamilName = "நாக ரூபம்",     tier = "animal",   chapter = 7, stats = new { speed = 3, combat = 4, stealth = 10 } },
        new { id = "Monkey",       tamilName = "கபி ரூபம்",     tier = "animal",   chapter = 8, stats = new { speed = 7, combat = 3, stealth = 7 } },
        new { id = "Wolf",         tamilName = "ஊதை ரூபம்",    tier = "animal",   chapter = 9, stats = new { speed = 7, combat = 7, stealth = 6 } },
        new { id = "Elephant",     tamilName = "யானை ரூபம்",   tier = "animal",   chapter = 13, stats = new { speed = 4, combat = 10, stealth = 1 } },
        new { id = "Yali",         tamilName = "யாளி",          tier = "mythical", chapter = 13, stats = new { speed = 8, combat = 10, stealth = 3 } },
        new { id = "Garuda",       tamilName = "கருடன்",        tier = "mythical", chapter = 14, stats = new { speed = 10, combat = 9, stealth = 5 } },
        new { id = "NagaGuardian", tamilName = "நாக காவலன்",   tier = "mythical", chapter = 15, stats = new { speed = 6, combat = 9, stealth = 7 } },
        new { id = "ShadowPeacock",tamilName = "நிழல் மயில்",  tier = "mythical", chapter = 17, stats = new { speed = 9, combat = 8, stealth = 9 } }
    });
})
.WithName("GetForms")
.WithSummary("Get all shapeshifting forms with stats")
.AllowAnonymous();

world.MapGet("/story", () =>
{
    return Results.Ok(new[]
    {
        new { act = 1, title = "The Awakening", chapters = new[]{ 1,2,3,4,5 }, summary = "Arul discovers his Maruvargal heritage. Iron Crown assassinates his grandfather. First transformation." },
        new { act = 2, title = "The Hunt", chapters = new[]{ 6,7,8,9,10,11,12 }, summary = "Journey across Tamil Nadu. All animal forms unlocked. Kaviya's betrayal revealed." },
        new { act = 3, title = "The Reckoning", chapters = new[]{ 13,14,15,16,17,18 }, summary = "Mythical forms awaken. Kaali defects. The Siddhar Realm gate opens." },
        new { act = 4, title = "The Convergence", chapters = new[]{ 19,20,21,22 }, summary = "Three-way conflict at Kanyakumari. Ramanathan's final form. Three possible endings." }
    });
})
.WithName("GetStory")
.WithSummary("Get story structure overview")
.AllowAnonymous();

// ============================================================
// LEADERBOARD
// ============================================================

app.MapGet("/api/leaderboard", async (DemoDb db) =>
{
    var entries = await db.Players
        .Join(db.Progressions, p => p.Id, prog => prog.PlayerId, (p, prog) => new
        {
            p.DisplayName,
            p.Region,
            prog.Level,
            prog.DharmaPoints,
            UnlockedFormCount = prog.UnlockedForms.Split(',').Length
        })
        .OrderByDescending(x => x.Level)
        .ThenByDescending(x => x.DharmaPoints)
        .Take(20)
        .ToListAsync();

    return Results.Ok(new { leaderboard = entries });
})
.WithTags("Social")
.WithName("GetLeaderboard")
.WithSummary("Global leaderboard by level and Dharma Points")
.AllowAnonymous();

// ============================================================
// HEALTH
// ============================================================
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "Maruvan Demo API", timestamp = DateTime.UtcNow }))
   .WithTags("System").AllowAnonymous();

app.MapGet("/", () => Results.Redirect("/index.html")).AllowAnonymous();

Console.WriteLine("""

  ███╗   ███╗ █████╗ ██████╗ ██╗   ██╗██╗   ██╗ █████╗ ███╗   ██╗
  ████╗ ████║██╔══██╗██╔══██╗██║   ██║██║   ██║██╔══██╗████╗  ██║
  ██╔████╔██║███████║██████╔╝██║   ██║██║   ██║███████║██╔██╗ ██║
  ██║╚██╔╝██║██╔══██║██╔══██╗██║   ██║╚██╗ ██╔╝██╔══██║██║╚██╗██║
  ██║ ╚═╝ ██║██║  ██║██║  ██║╚██████╔╝ ╚████╔╝ ██║  ██║██║ ╚████║
  ╚═╝     ╚═╝╚═╝  ╚═╝╚═╝  ╚═╝ ╚═════╝   ╚═══╝  ╚═╝  ╚═╝╚═╝  ╚═══╝
  Shadow of the Siddhars — Backend API Demo
  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
  Swagger UI → http://localhost:5050
  Health     → http://localhost:5050/health
  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

""");

app.Run();

// ============================================================
// HELPERS
// ============================================================

static string GenerateToken(Player player)
{
    const string JwtKey = "maruvan-demo-secret-key-32chars-min!";
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        issuer: JwtIssuer,
        audience: JwtAudience,
        claims: [
            new Claim("sub", player.Id.ToString()),
            new Claim("username", player.Username),
            new Claim("displayName", player.DisplayName),
            new Claim("region", player.Region)
        ],
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: creds
    );
    return new JwtSecurityTokenHandler().WriteToken(token);
}

static void SeedDemoData(DemoDb db)
{
    if (db.Players.Any()) return;

    var testPlayer = new Player
    {
        Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
        Username = "arul_varman",
        Email = "arul@maruvargal.com",
        DisplayName = "ஆருல் வர்மன்",
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Maruvargal@1"),
        Region = "IN",
        CreatedAt = DateTime.UtcNow.AddDays(-7)
    };

    db.Players.Add(testPlayer);
    db.Progressions.Add(new PlayerProgression
    {
        Id = Guid.NewGuid(),
        PlayerId = testPlayer.Id,
        Level = 12,
        CurrentXP = 1850,
        DharmaPoints = 340,
        Currency = 2500,
        PremiumCurrency = 300,
        SkillPoints = 5,
        UnlockedForms = "Human,Eagle,Tiger,Snake,Monkey",
        CompletedQuests = "main_ch1_awakening,main_ch2_roots,main_ch3_steel,main_ch4_voices,main_ch5_city",
        LastRegion = "kodaikanal"
    });

    db.SaveChanges();
}

// ============================================================
// MODELS
// ============================================================

class DemoDb(DbContextOptions<DemoDb> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<PlayerProgression> Progressions => Set<PlayerProgression>();
}

class Player
{
    public Guid Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Region { get; set; } = "IN";
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

class PlayerProgression
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public int Level { get; set; } = 1;
    public float CurrentXP { get; set; }
    public int DharmaPoints { get; set; }
    public int Currency { get; set; }
    public int PremiumCurrency { get; set; }
    public int SkillPoints { get; set; }
    public string UnlockedForms { get; set; } = "Human";
    public string? CompletedQuests { get; set; }
    public string LastRegion { get; set; } = "chennai";
}

// Request types
record RegisterRequest(string Username, string Email, string Password, string DisplayName, string? Region);
record LoginRequest(string UsernameOrEmail, string Password);
record GainXPRequest(float Amount);
record UnlockFormRequest(string FormId);
record CompleteQuestRequest(string QuestId, int XPReward, int CurrencyReward, int DharmaChange);
