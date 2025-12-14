using DiscussionApi.Data;
using DiscussionApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=discussion.db"));

// Identity
builder.Services
    .AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager<SignInManager<IdentityUser>>();

// Cookie auth
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme);

// Authorization
builder.Services.AddAuthorization();

// CORS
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

// Create DB and seed users/roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // Make sure the database exists
    var db = services.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();

    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    // Create the main roles
    var roles = new[] { "User", "Moderator", "Admin" };
    foreach (var r in roles)
    {
        if (!await roleManager.RoleExistsAsync(r))
        {
            await roleManager.CreateAsync(new IdentityRole(r));
        }
    }

    // Create a user if missing
    async Task EnsureUserAsync(string userName, string email, string password, string roleName)
    {
        var existing = await userManager.FindByNameAsync(userName);
        if (existing != null) return;

        var user = new IdentityUser
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, roleName);
        }
    }

    // Default login password
    const string defaultPassword = "Password123!";
    await EnsureUserAsync("testuser", "testuser@example.com", defaultPassword, "User");
    await EnsureUserAsync("moduser", "moduser@example.com", defaultPassword, "Moderator");
    await EnsureUserAsync("adminuser", "adminuser@example.com", defaultPassword, "Admin");
}

// Middleware
app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

// Simple status message
app.MapGet("/", () => "Discussion API is running");

// -------------------- Helpers --------------------

// Shape a topic for the app
static TopicDto ToTopicDto(Topic t)
{
    // Count upvotes and downvotes
    var up = t.Votes.Count(v => v.IsUpvote);
    var down = t.Votes.Count(v => !v.IsUpvote);

    return new TopicDto
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt,
        AuthorId = t.AuthorId ?? string.Empty,
        AuthorName = t.Author != null ? t.Author.UserName : null,
        Up = up,
        Down = down,
        IsFlagged = t.IsFlagged,
        FlaggedByUserId = t.FlaggedByUserId,
        FlaggedAt = t.FlaggedAt
    };
}

// Shape a comment for the app
static CommentDto ToCommentDto(Comment c)
{
    return new CommentDto
    {
        Id = c.Id,
        TopicId = c.TopicId,
        ParentCommentId = c.ParentCommentId,
        AuthorId = c.AuthorId ?? string.Empty,
        AuthorName = c.Author != null ? c.Author.UserName : null,
        Content = c.Content,
        CreatedAt = c.CreatedAt,
        Up = c.Votes.Count(v => v.IsUpvote),
        Down = c.Votes.Count(v => !v.IsUpvote)
    };
}

// Get the current user and their roles
static async Task<(IdentityUser? user, List<string> roles)> GetUserAndRolesAsync(
    HttpContext ctx,
    UserManager<IdentityUser> users)
{
    var u = await users.GetUserAsync(ctx.User);
    if (u == null) return (null, new List<string>());

    var r = await users.GetRolesAsync(u);
    return (u, r.ToList());
}

// Check if a role is present
static bool HasRole(List<string> roles, string roleName)
{
    return roles.Any(r => string.Equals(r, roleName, StringComparison.OrdinalIgnoreCase));
}

// ================= AUTH ENDPOINTS =================

// Create a new account
app.MapPost("/auth/register", async (
    RegisterDto dto,
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signin) =>
{
    // Make sure the user filled in everything
    if (dto is null ||
        string.IsNullOrWhiteSpace(dto.UserName) ||
        string.IsNullOrWhiteSpace(dto.Email) ||
        string.IsNullOrWhiteSpace(dto.Password))
    {
        return Results.BadRequest(new { message = "Username, email, and password are required." });
    }

    var user = new IdentityUser
    {
        UserName = dto.UserName.Trim(),
        Email = dto.Email.Trim()
    };

    var result = await users.CreateAsync(user, dto.Password);
    if (!result.Succeeded)
    {
        // Send back what went wrong
        var errors = result.Errors.Select(e => e.Description);
        return Results.BadRequest(new { errors });
    }

    // Log them in right away
    await signin.SignInAsync(user, isPersistent: false);

    return Results.Ok(new { message = "Registered successfully.", user = user.UserName });
});

// Log in
app.MapPost("/auth/login", async (
    LoginDto dto,
    SignInManager<IdentityUser> signin,
    UserManager<IdentityUser> users) =>
{
    // Make sure they entered a username and password
    if (dto is null ||
        string.IsNullOrWhiteSpace(dto.UserName) ||
        string.IsNullOrWhiteSpace(dto.Password))
    {
        return Results.BadRequest(new { message = "Username and password are required." });
    }

    var user = await users.FindByNameAsync(dto.UserName.Trim());
    if (user == null)
    {
        // Don't reveal which part was wrong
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

// Log out
app.MapPost("/auth/logout", async (SignInManager<IdentityUser> signin) =>
{
    await signin.SignOutAsync();
    return Results.Ok(new { message = "Logged out." });
}).RequireAuthorization();

// Show who is logged in
app.MapGet("/auth/me", async (
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    var user = await users.GetUserAsync(ctx.User);
    if (user == null)
    {
        // Not logged in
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
}).RequireAuthorization();

// ================= ADMIN ENDPOINTS =================

// List all users
app.MapGet("/admin/users", async (UserManager<IdentityUser> users) =>
{
    var all = await users.Users
        .OrderBy(u => u.UserName)
        .ToListAsync();

    var result = new List<object>();

    foreach (var u in all)
    {
        // Include each user's roles
        var roles = await users.GetRolesAsync(u);
        result.Add(new
        {
            id = u.Id,
            username = u.UserName,
            email = u.Email,
            roles = roles.ToArray()
        });
    }

    return Results.Ok(result);
}).RequireAuthorization(p => p.RequireRole("Admin"));

// Show a user's activity
app.MapGet("/admin/userlog", async (
    string? userId,
    AppDbContext db) =>
{
    var topicsQ = db.Topics
        .Include(t => t.Author)
        .AsQueryable();

    var commentsQ = db.Comments
        .Include(c => c.Author)
        .AsQueryable();

    // Filter by user if provided
    if (!string.IsNullOrWhiteSpace(userId))
    {
        topicsQ = topicsQ.Where(t => t.AuthorId == userId);
        commentsQ = commentsQ.Where(c => c.AuthorId == userId);
    }

    // List topic creations
    var topicEvents = await topicsQ
        .OrderByDescending(t => t.CreatedAt)
        .Select(t => new
        {
            type = "topic",
            action = "created",
            id = t.Id,
            title = t.Title,
            content = t.Description,
            username = t.Author != null ? t.Author.UserName : null,
            createdAt = t.CreatedAt
        })
        .ToListAsync();

    // List comment and reply creations
    var commentEvents = await commentsQ
        .OrderByDescending(c => c.CreatedAt)
        .Select(c => new
        {
            type = c.ParentCommentId == null ? "comment" : "reply",
            action = "created",
            id = c.Id,
            topicId = c.TopicId,
            parentCommentId = c.ParentCommentId,
            content = c.Content,
            username = c.Author != null ? c.Author.UserName : null,
            createdAt = c.CreatedAt
        })
        .ToListAsync();

    // Combine both lists
    var combined = topicEvents
        .Cast<object>()
        .Concat(commentEvents.Cast<object>())
        .ToList();

    return Results.Ok(combined);
}).RequireAuthorization(p => p.RequireRole("Admin"));

// ================= TOPICS =================

// Get all topics
app.MapGet("/topics", async (AppDbContext db) =>
{
    var topics = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .OrderBy(t => t.Id)
        .ToListAsync();

    return Results.Ok(topics.Select(ToTopicDto));
});

// Get my topics
app.MapGet("/topics/mine", async (
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    var user = await users.GetUserAsync(ctx.User);
    if (user == null) return Results.Unauthorized();

    // Only topics created by the logged-in user
    var topics = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .Where(t => t.AuthorId == user.Id)
        .OrderByDescending(t => t.CreatedAt)
        .ToListAsync();

    return Results.Ok(topics.Select(ToTopicDto));
}).RequireAuthorization();

// Get flagged topics (Mod/Admin)
app.MapGet("/topics/flagged", async (AppDbContext db) =>
{
    // Topics waiting for review
    var topics = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .Where(t => t.IsFlagged)
        .OrderByDescending(t => t.FlaggedAt ?? t.UpdatedAt)
        .ToListAsync();

    return Results.Ok(topics.Select(ToTopicDto));
}).RequireAuthorization(p => p.RequireRole("Moderator", "Admin"));

// Get one topic
app.MapGet("/topics/{id:int}", async (int id, AppDbContext db) =>
{
    if (id <= 0) return Results.BadRequest(new { message = "Topic id must be a positive number." });

    var topic = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .FirstOrDefaultAsync(t => t.Id == id);

    if (topic == null) return Results.NotFound(new { message = "Topic not found." });

    return Results.Ok(ToTopicDto(topic));
});

// Create topic
app.MapPost("/topics", async (
    TopicCreateDto dto,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    // Make sure a title was provided
    if (dto is null || string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest(new { message = "Title is required." });

    var title = dto.Title.Trim();
    if (title.Length > 200)
        return Results.BadRequest(new { message = "Title must be 200 characters or less." });

    var description = dto.Description?.Trim() ?? string.Empty;
    if (description.Length > 2000)
        return Results.BadRequest(new { message = "Description must be 2000 characters or less." });

    var user = await users.GetUserAsync(ctx.User);
    if (user == null) return Results.Unauthorized();

    var now = DateTime.UtcNow;

    // Save the new topic
    var topic = new Topic
    {
        Title = title,
        Description = description,
        CreatedAt = now,
        UpdatedAt = now,
        AuthorId = user.Id,
        IsFlagged = false,
        FlaggedByUserId = null,
        FlaggedAt = null
    };

    db.Topics.Add(topic);
    await db.SaveChangesAsync();

    topic.Author = user;

    return Results.Created($"/topics/{topic.Id}", ToTopicDto(topic));
}).RequireAuthorization();

// Update topic (author, or Admin, or Mod if flagged)
app.MapPut("/topics/{id:int}", async (
    int id,
    TopicCreateDto dto,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0) return Results.BadRequest(new { message = "Topic id must be a positive number." });

    if (dto is null || string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest(new { message = "Title is required." });

    var title = dto.Title.Trim();
    if (title.Length > 200)
        return Results.BadRequest(new { message = "Title must be 200 characters or less." });

    var description = dto.Description?.Trim() ?? string.Empty;
    if (description.Length > 2000)
        return Results.BadRequest(new { message = "Description must be 2000 characters or less." });

    var (user, roles) = await GetUserAndRolesAsync(ctx, users);
    if (user == null) return Results.Unauthorized();

    var topic = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .FirstOrDefaultAsync(t => t.Id == id);

    if (topic == null) return Results.NotFound(new { message = "Topic not found." });

    var isAdmin = HasRole(roles, "Admin");
    var isMod = HasRole(roles, "Moderator");
    var isAuthor = string.Equals(topic.AuthorId, user.Id, StringComparison.Ordinal);

    // Only allowed people can edit
    if (!isAdmin && !isAuthor)
    {
        if (!(isMod && topic.IsFlagged))
        {
            return Results.Forbid();
        }
    }

    // Save the updated text
    topic.Title = title;
    topic.Description = description;
    topic.UpdatedAt = DateTime.UtcNow;

    await db.SaveChangesAsync();

    return Results.Ok(ToTopicDto(topic));
}).RequireAuthorization();

// Delete topic (author, Admin, or Mod if flagged)
app.MapDelete("/topics/{id:int}", async (
    int id,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0) return Results.BadRequest(new { message = "Topic id must be a positive number." });

    var (user, roles) = await GetUserAndRolesAsync(ctx, users);
    if (user == null) return Results.Unauthorized();

    var topic = await db.Topics.FirstOrDefaultAsync(t => t.Id == id);
    if (topic == null) return Results.NotFound(new { message = "Topic not found." });

    var isAdmin = HasRole(roles, "Admin");
    var isMod = HasRole(roles, "Moderator");
    var isAuthor = string.Equals(topic.AuthorId, user.Id, StringComparison.Ordinal);

    // Only allowed people can delete
    if (!isAdmin && !isAuthor)
    {
        if (!(isMod && topic.IsFlagged))
        {
            return Results.Forbid();
        }
    }

    db.Topics.Remove(topic);
    await db.SaveChangesAsync();

    return Results.NoContent();
}).RequireAuthorization();

// Toggle flag (User only)
app.MapPost("/topics/{id:int}/flag", async (
    int id,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0) return Results.BadRequest(new { message = "Topic id must be a positive number." });

    var (user, roles) = await GetUserAndRolesAsync(ctx, users);
    if (user == null) return Results.Unauthorized();

    // Only regular users can flag
    if (!HasRole(roles, "User"))
        return Results.Forbid();

    var topic = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .FirstOrDefaultAsync(t => t.Id == id);

    if (topic == null) return Results.NotFound(new { message = "Topic not found." });

    // Switch between flagged and unflagged
    if (!topic.IsFlagged)
    {
        topic.IsFlagged = true;
        topic.FlaggedByUserId = user.Id;
        topic.FlaggedAt = DateTime.UtcNow;
    }
    else
    {
        topic.IsFlagged = false;
        topic.FlaggedByUserId = null;
        topic.FlaggedAt = null;
    }

    topic.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    return Results.Ok(ToTopicDto(topic));
}).RequireAuthorization();

// Approve (unflag) (Mod/Admin)
app.MapPost("/topics/{id:int}/approve", async (int id, AppDbContext db) =>
{
    if (id <= 0) return Results.BadRequest(new { message = "Topic id must be a positive number." });

    var topic = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .FirstOrDefaultAsync(t => t.Id == id);

    if (topic == null) return Results.NotFound(new { message = "Topic not found." });

    // Clear the flag
    topic.IsFlagged = false;
    topic.FlaggedByUserId = null;
    topic.FlaggedAt = null;
    topic.UpdatedAt = DateTime.UtcNow;

    await db.SaveChangesAsync();

    return Results.Ok(ToTopicDto(topic));
}).RequireAuthorization(p => p.RequireRole("Moderator", "Admin"));

// Vote (one per user per topic)
app.MapPost("/topics/{id:int}/vote", async (
    int id,
    TopicVoteRequest body,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0)
        return Results.BadRequest(new { message = "Topic id must be a positive number." });

    var user = await users.GetUserAsync(ctx.User);
    if (user == null) return Results.Unauthorized();

    var topicExists = await db.Topics.AnyAsync(t => t.Id == id);
    if (!topicExists) return Results.NotFound(new { message = "Topic not found." });

    // Find this user's vote if it exists
    var existingVote = await db.TopicVotes
        .FirstOrDefaultAsync(v => v.TopicId == id && v.UserId == user.Id);

    if (existingVote == null)
    {
        // Add a new vote
        db.TopicVotes.Add(new TopicVote
        {
            TopicId = id,
            UserId = user.Id,
            IsUpvote = body.IsUpvote
        });
    }
    else
    {
        // Remove or change the vote
        if (existingVote.IsUpvote && !body.IsUpvote)
        {
            db.TopicVotes.Remove(existingVote);
        }
        else if (!existingVote.IsUpvote && body.IsUpvote)
        {
            existingVote.IsUpvote = true;
        }
    }

    await db.SaveChangesAsync();

    var topic = await db.Topics
        .Include(t => t.Votes)
        .Include(t => t.Author)
        .FirstOrDefaultAsync(t => t.Id == id);

    if (topic == null) return Results.NotFound(new { message = "Topic not found after vote." });

    return Results.Ok(ToTopicDto(topic));
}).RequireAuthorization();

// ================= COMMENTS =================

// Get comments by topic
app.MapGet("/comments", async (int topicId, AppDbContext db) =>
{
    // Make sure the topicId looks valid
    if (topicId <= 0)
    {
        return Results.BadRequest(new { message = "topicId must be a positive number." });
    }

    var exists = await db.Topics.AnyAsync(t => t.Id == topicId);
    if (!exists)
    {
        return Results.NotFound(new { message = "Topic not found." });
    }

    // Get all comments for the topic
    var comments = await db.Comments
        .Where(c => c.TopicId == topicId)
        .Include(c => c.Votes)
        .Include(c => c.Author)
        .OrderBy(c => c.CreatedAt)
        .ToListAsync();

    return Results.Ok(comments.Select(ToCommentDto));
});

// Create comment (or reply)
app.MapPost("/comments", async (
    CommentCreateDto dto,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    // Make sure the request has what we need
    if (dto is null)
        return Results.BadRequest(new { message = "Body is required." });

    if (dto.TopicId <= 0)
        return Results.BadRequest(new { message = "TopicId must be a positive number." });

    if (string.IsNullOrWhiteSpace(dto.Content))
        return Results.BadRequest(new { message = "Content is required." });

    var content = dto.Content.Trim();
    if (content.Length > 2000)
        return Results.BadRequest(new { message = "Content must be 2000 characters or less." });

    var (user, roles) = await GetUserAndRolesAsync(ctx, users);
    if (user == null) return Results.Unauthorized();

    var topicExists = await db.Topics.AnyAsync(t => t.Id == dto.TopicId);
    if (!topicExists) return Results.NotFound(new { message = "Topic not found." });

    // If replying, make sure the parent comment exists
    if (dto.ParentCommentId != null)
    {
        var parentExists = await db.Comments.AnyAsync(c => c.Id == dto.ParentCommentId && c.TopicId == dto.TopicId);
        if (!parentExists) return Results.BadRequest(new { message = "Parent comment not found." });
    }

    var now = DateTime.UtcNow;

    // Save the new comment
    var comment = new Comment
    {
        TopicId = dto.TopicId,
        ParentCommentId = dto.ParentCommentId,
        AuthorId = user.Id,
        Content = content,
        CreatedAt = now,
        IsFlagged = false,
        FlaggedByUserId = null,
        FlaggedAt = null
    };

    db.Comments.Add(comment);
    await db.SaveChangesAsync();

    comment.Author = user;

    var saved = await db.Comments
        .Include(c => c.Votes)
        .Include(c => c.Author)
        .FirstAsync(c => c.Id == comment.Id);

    return Results.Created($"/comments/{saved.Id}", ToCommentDto(saved));
}).RequireAuthorization();

// Update comment (author, Admin, or Mod if flagged)
app.MapPut("/comments/{id:int}", async (
    int id,
    CommentUpdateDto dto,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0)
        return Results.BadRequest(new { message = "Comment id must be a positive number." });

    if (dto is null || string.IsNullOrWhiteSpace(dto.Content))
        return Results.BadRequest(new { message = "Content is required." });

    var content = dto.Content.Trim();
    if (content.Length > 2000)
        return Results.BadRequest(new { message = "Content must be 2000 characters or less." });

    var (user, roles) = await GetUserAndRolesAsync(ctx, users);
    if (user == null) return Results.Unauthorized();

    var comment = await db.Comments
        .Include(c => c.Votes)
        .Include(c => c.Author)
        .FirstOrDefaultAsync(c => c.Id == id);

    if (comment == null) return Results.NotFound(new { message = "Comment not found." });

    var isAdmin = HasRole(roles, "Admin");
    var isMod = HasRole(roles, "Moderator");
    var isAuthor = string.Equals(comment.AuthorId, user.Id, StringComparison.Ordinal);

    // Only allowed people can edit
    if (!isAdmin && !isAuthor)
    {
        if (!(isMod && comment.IsFlagged))
        {
            return Results.Forbid();
        }
    }

    // Save the updated text
    comment.Content = content;
    await db.SaveChangesAsync();

    return Results.Ok(ToCommentDto(comment));
}).RequireAuthorization();

// Delete comment (author, Admin, or Mod if flagged)
app.MapDelete("/comments/{id:int}", async (
    int id,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0)
        return Results.BadRequest(new { message = "Comment id must be a positive number." });

    var (user, roles) = await GetUserAndRolesAsync(ctx, users);
    if (user == null) return Results.Unauthorized();

    var comment = await db.Comments.FirstOrDefaultAsync(c => c.Id == id);
    if (comment == null) return Results.NotFound(new { message = "Comment not found." });

    var isAdmin = HasRole(roles, "Admin");
    var isMod = HasRole(roles, "Moderator");
    var isAuthor = string.Equals(comment.AuthorId, user.Id, StringComparison.Ordinal);

    // Only allowed people can delete
    if (!isAdmin && !isAuthor)
    {
        if (!(isMod && comment.IsFlagged))
        {
            return Results.Forbid();
        }
    }

    db.Comments.Remove(comment);
    await db.SaveChangesAsync();

    return Results.NoContent();
}).RequireAuthorization();

// Vote comment (one per user per comment)
app.MapPost("/comments/{id:int}/vote", async (
    int id,
    CommentVoteRequest body,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0)
        return Results.BadRequest(new { message = "Comment id must be a positive number." });

    var user = await users.GetUserAsync(ctx.User);
    if (user == null) return Results.Unauthorized();

    var exists = await db.Comments.AnyAsync(c => c.Id == id);
    if (!exists) return Results.NotFound(new { message = "Comment not found." });

    // Find this user's vote if it exists
    var existingVote = await db.CommentVotes
        .FirstOrDefaultAsync(v => v.CommentId == id && v.UserId == user.Id);

    if (existingVote == null)
    {
        // Add a new vote
        db.CommentVotes.Add(new CommentVote
        {
            CommentId = id,
            UserId = user.Id,
            IsUpvote = body.IsUpvote
        });
    }
    else
    {
        // Remove or change the vote
        if (existingVote.IsUpvote && !body.IsUpvote)
        {
            db.CommentVotes.Remove(existingVote);
        }
        else if (!existingVote.IsUpvote && body.IsUpvote)
        {
            existingVote.IsUpvote = true;
        }
    }

    await db.SaveChangesAsync();

    var comment = await db.Comments
        .Include(c => c.Votes)
        .Include(c => c.Author)
        .FirstOrDefaultAsync(c => c.Id == id);

    if (comment == null) return Results.NotFound(new { message = "Comment not found after vote." });

    return Results.Ok(ToCommentDto(comment));
}).RequireAuthorization();

// Toggle flag comment (User only)
app.MapPost("/comments/{id:int}/flag", async (
    int id,
    AppDbContext db,
    HttpContext ctx,
    UserManager<IdentityUser> users) =>
{
    if (id <= 0)
        return Results.BadRequest(new { message = "Comment id must be a positive number." });

    var (user, roles) = await GetUserAndRolesAsync(ctx, users);
    if (user == null) return Results.Unauthorized();

    // Only regular users can flag
    if (!HasRole(roles, "User"))
        return Results.Forbid();

    var comment = await db.Comments
        .Include(c => c.Votes)
        .Include(c => c.Author)
        .FirstOrDefaultAsync(t => t.Id == id);

    if (comment == null) return Results.NotFound(new { message = "Comment not found." });

    // Switch between flagged and unflagged
    if (!comment.IsFlagged)
    {
        comment.IsFlagged = true;
        comment.FlaggedByUserId = user.Id;
        comment.FlaggedAt = DateTime.UtcNow;
    }
    else
    {
        comment.IsFlagged = false;
        comment.FlaggedByUserId = null;
        comment.FlaggedAt = null;
    }

    await db.SaveChangesAsync();

    return Results.Ok(ToCommentDto(comment));
}).RequireAuthorization();

// Get flagged comments (Mod/Admin)
app.MapGet("/comments/flagged", async (AppDbContext db) =>
{
    // Comments waiting for review
    var comments = await db.Comments
        .Where(c => c.IsFlagged)
        .Include(c => c.Votes)
        .Include(c => c.Author)
        .OrderByDescending(c => c.FlaggedAt ?? c.CreatedAt)
        .ToListAsync();

    return Results.Ok(comments.Select(ToCommentDto));
}).RequireAuthorization(p => p.RequireRole("Moderator", "Admin"));

// Approve flagged comment (Mod/Admin)
app.MapPost("/comments/{id:int}/approve", async (int id, AppDbContext db) =>
{
    if (id <= 0)
        return Results.BadRequest(new { message = "Comment id must be a positive number." });

    var comment = await db.Comments
        .Include(c => c.Votes)
        .Include(c => c.Author)
        .FirstOrDefaultAsync(c => c.Id == id);

    if (comment == null) return Results.NotFound(new { message = "Comment not found." });

    // Clear the flag
    comment.IsFlagged = false;
    comment.FlaggedByUserId = null;
    comment.FlaggedAt = null;

    await db.SaveChangesAsync();

    return Results.Ok(ToCommentDto(comment));
}).RequireAuthorization(p => p.RequireRole("Moderator", "Admin"));

app.Run();

// Inline DTOs
record RegisterDto(string UserName, string Email, string Password);
record LoginDto(string UserName, string Password);
record TopicVoteRequest(bool IsUpvote);
record CommentVoteRequest(bool IsUpvote);

// Data sent when creating a comment
public record CommentCreateDto(int TopicId, string Content, int? ParentCommentId);

// Data sent when updating a comment
public record CommentUpdateDto(string Content);