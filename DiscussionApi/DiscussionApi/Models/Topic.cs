using Microsoft.AspNetCore.Identity;

namespace DiscussionApi.Models;

// Topic entity
public class Topic
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // When created/updated
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Who wrote the topic
    public string AuthorId { get; set; } = string.Empty;

    public IdentityUser? Author { get; set; }

    // All comments for this topic
    public List<Comment> Comments { get; set; } = new();

    // All votes for this topic
    public List<TopicVote> Votes { get; set; } = new();
}