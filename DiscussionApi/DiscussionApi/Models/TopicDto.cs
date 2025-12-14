namespace DiscussionApi.Models;

public class TopicDto
{
    // Topic ID
    public int Id { get; set; }

    // Topic title
    public string Title { get; set; } = string.Empty;

    // Topic description
    public string Description { get; set; } = string.Empty;

    // Creation time
    public DateTime CreatedAt { get; set; }

    // Last update time
    public DateTime UpdatedAt { get; set; }

    // Author user ID
    public string AuthorId { get; set; } = string.Empty;

    // Author display name
    public string? AuthorName { get; set; }

    // Upvote count
    public int Up { get; set; }

    // Downvote count
    public int Down { get; set; }

    // Flag status
    public bool IsFlagged { get; set; }

    // Who flagged it
    public string? FlaggedByUserId { get; set; }

    // When flagged
    public DateTime? FlaggedAt { get; set; }
}