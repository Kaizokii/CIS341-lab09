using DiscussionApi.Data;
using DiscussionApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext with SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=discussion.db"));

// Identity services
builder.Services
    .AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager<SignInManager<IdentityUser>>();

// Cookie authentication
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme);

// Authorization
builder.Services.AddAuthorization();

// CORS for Vue app
const string CorsPolicy = "FrontendPolicy";

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Create/migrate database and seed default Identity user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var db = services.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    // Seed default role and user here (inline, no extra method)
    const string roleName = "User";
    const string userName = "testuser";
    const string email = "testuser@example.com";
    const string password = "Password123!";

    // Create role if needed
    if (!await roleManager.RoleExistsAsync(roleName))
    {
        await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    // Create user if needed
    var existingUser = await userManager.FindByNameAsync(userName);
    if (existingUser == null)
    {
        var user = new IdentityUser
        {
            Id = "user1",
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, roleName);
        }
        // In a real app you might log errors here if result fails
    }
}

// Middleware
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

// Simple test endpoint
app.MapGet("/", () => "Discussion API is running");

// =============== AUTH ENDPOINTS ===============

// Register a new user
app.MapPost("/auth/register", async (
    RegisterDto dto,
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signin) =>
{
    var user = new IdentityUser
    {
        UserName = dto.UserName,
        Email = dto.Email
    };

    var result = await users.CreateAsync(user, dto.Password);
    if (!result.Succeeded)
    {
        var errors = result.Errors.Select(e => e.Description);
        return Results.BadRequest(new { errors });
    }

    await signin.SignInAsync(user, isPersistent: false);

    return Results.Ok(new
    {
        message = "Registered successfully.",
        user = user.UserName
    });
});

// Login user
app.MapPost("/auth/login", async (
    LoginDto dto,
    SignInManager<IdentityUser> signin,
    UserManager<IdentityUser> users) =>
{
    var user = await users.FindByNameAsync(dto.UserName);
    if (user == null)
    {
        return Results.BadRequest(new { message = "Invalid username or password." });
    }

    var result = await signin.PasswordSignInAsync(
        user,
        dto.Password,
        isPersistent: false,
        lockoutOnFailure: false);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new { message = "Invalid username or password." });
    }

    return Results.Ok(new { message = "Logged in." });
});

// Logout user
app.MapPost("/auth/logout", async (SignInManager<IdentityUser> signin) =>
{
    await signin.SignOutAsync();
    return Results.Ok(new { message = "Logged out." });
});

// Get current logged in user
app.MapGet("/auth/me", async (
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    var user = await users.GetUserAsync(ctx.User);
    if (user == null)
    {
        return Results.Ok(new { isAuthenticated = false });
    }

    var roles = await users.GetRolesAsync(user);

    return Results.Ok(new
    {
        isAuthenticated = true,
        username = user.UserName,
        email = user.Email,
        roles
    });
});

// =============== TOPIC + COMMENT ENDPOINTS ===============

// GET /topics - list of topics
app.MapGet("/topics", async (AppDbContext db) =>
{
    var topics = await db.Topics
        .Include(t => t.Votes)
        .OrderBy(t => t.Id)
        .Select(t => new TopicDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            Up = t.Votes.Count(v => v.IsUpvote),
            Down = t.Votes.Count(v => !v.IsUpvote)
        })
        .ToListAsync();

    return Results.Ok(topics);
});

// GET /topics/{id} - single topic
app.MapGet("/topics/{id:int}", async (int id, AppDbContext db) =>
{
    var topic = await db.Topics
        .Include(t => t.Votes)
        .Where(t => t.Id == id)
        .Select(t => new TopicDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            Up = t.Votes.Count(v => v.IsUpvote),
            Down = t.Votes.Count(v => !v.IsUpvote)
        })
        .FirstOrDefaultAsync();

    if (topic == null)
    {
        return Results.NotFound(new { message = "Topic not found." });
    }

    return Results.Ok(topic);
});

// GET /comments?topicId=ID - comments for a topic
app.MapGet("/comments", async (int topicId, AppDbContext db) =>
{
    var exists = await db.Topics.AnyAsync(t => t.Id == topicId);
    if (!exists)
    {
        return Results.NotFound(new { message = "Topic not found." });
    }

    var comments = await db.Comments
        .Where(c => c.TopicId == topicId)
        .Include(c => c.Votes)
        .OrderBy(c => c.CreatedAt)
        .Select(c => new CommentDto
        {
            Id = c.Id,
            TopicId = c.TopicId,
            AuthorId = c.AuthorId,
            Content = c.Content,
            CreatedAt = c.CreatedAt,
            Up = c.Votes.Count(v => v.IsUpvote),
            Down = c.Votes.Count(v => !v.IsUpvote)
        })
        .ToListAsync();

    return Results.Ok(comments);
});

// POST /topics - create a new topic
app.MapPost("/topics", async (TopicCreateDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Title))
    {
        return Results.BadRequest(new { message = "Title is required." });
    }

    var now = DateTime.UtcNow;

    var topic = new Topic
    {
        Title = dto.Title.Trim(),
        Description = dto.Description?.Trim() ?? string.Empty,
        CreatedAt = now,
        UpdatedAt = now
        // No UpVotes / DownVotes on the entity; votes come from TopicVotes
    };

    db.Topics.Add(topic);
    await db.SaveChangesAsync();

    var result = new TopicDto
    {
        Id = topic.Id,
        Title = topic.Title,
        Description = topic.Description,
        CreatedAt = topic.CreatedAt,
        UpdatedAt = topic.UpdatedAt,
        Up = 0,
        Down = 0
    };

    return Results.Created($"/topics/{topic.Id}", result);
});

app.Run();

// Types for auth DTOs
record RegisterDto(string UserName, string Email, string Password);
record LoginDto(string UserName, string Password);