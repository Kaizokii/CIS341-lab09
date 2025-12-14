using Microsoft.AspNetCore.Identity;

namespace DiscussionApi.Models;

// Topic entity
public class Topic
{
    // Topic ID
    public int Id { get; set; }

    // Topic title
    public string Title { get; set; } = string.Empty;

    // Topic description
    public string Description { get; set; } = string.Empty;

    // Creation time
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Last update time
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Topic author ID
    public string? AuthorId { get; set; }

    // Topic author
    public IdentityUser? Author { get; set; }

    // Flag status
    public bool IsFlagged { get; set; } = false;

    // Who flagged it
    public string? FlaggedByUserId { get; set; }

    // When flagged
    public DateTime? FlaggedAt { get; set; }

    // Topic comments
    public List<Comment> Comments { get; set; } = new();

    // Topic votes
    public List<TopicVote> Votes { get; set; } = new();
}