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

    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<TopicVote> TopicVotes => Set<TopicVote>();
    public DbSet<CommentVote> CommentVotes => Set<CommentVote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var seedDate = new DateTime(2024, 11, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Topic>().HasData(
            new Topic
            {
                Id = 1,
                Title = "Welcome to the forum",
                Description = "Introduce yourself and say hi!",
                CreatedAt = seedDate,
                UpdatedAt = seedDate,
                IsFlagged = false
            },
            new Topic
            {
                Id = 2,
                Title = "How does this app work?",
                Description = "Ask questions about the app here.",
                CreatedAt = seedDate,
                UpdatedAt = seedDate,
                IsFlagged = false
            }
        );

        modelBuilder.Entity<Comment>().HasData(
            new Comment
            {
                Id = 1,
                TopicId = 1,
                Content = "Hi everyone!",
                CreatedAt = seedDate,
            },
            new Comment
            {
                Id = 2,
                TopicId = 2,
                Content = "You can view topics and add posts.",
                CreatedAt = seedDate,
            }
        );
    }
}