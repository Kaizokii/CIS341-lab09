using DiscussionApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DiscussionApi.Data;

// App database for Identity + app entities
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Topics
    public DbSet<Topic> Topics => Set<Topic>();

    public DbSet<TopicVote> TopicVotes => Set<TopicVote>();

    // Comments
    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<CommentVote> CommentVotes => Set<CommentVote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Fixed date for seeded data
        var seedDate = new DateTime(2024, 11, 1, 0, 0, 0, DateTimeKind.Utc);

        // Seed topics
        modelBuilder.Entity<Topic>().HasData(
            new Topic
            {
                Id = 1,
                Title = "Welcome to the forum",
                Description = "Introduce yourself and say hi!",
                CreatedAt = seedDate,
                UpdatedAt = seedDate,
                AuthorId = "user1"
            },
            new Topic
            {
                Id = 2,
                Title = "How does this app work?",
                Description = "Ask questions about the app here.",
                CreatedAt = seedDate,
                UpdatedAt = seedDate,
                AuthorId = "user1"
            }
        );

        // Seed comments
        modelBuilder.Entity<Comment>().HasData(
            new Comment
            {
                Id = 1,
                TopicId = 1,
                Content = "Hi everyone!",
                AuthorId = "user1",
                CreatedAt = seedDate,
            },
            new Comment
            {
                Id = 2,
                TopicId = 2,
                Content = "You can view topics and add posts.",
                AuthorId = "user1",
                CreatedAt = seedDate,
            }
        );
    }
}