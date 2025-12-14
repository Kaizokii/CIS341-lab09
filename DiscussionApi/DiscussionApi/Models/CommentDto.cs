namespace DiscussionApi.Models;

public class CommentDto
{
    // Comment ID
    public int Id { get; set; }

    // Topic ID
    public int TopicId { get; set; }

    // Parent comment ID
    public int? ParentCommentId { get; set; }

    // Author user ID
    public string AuthorId { get; set; } = string.Empty;

    // Author display name
    public string? AuthorName { get; set; }

    // Comment text
    public string Content { get; set; } = string.Empty;

    // Creation time
    public DateTime CreatedAt { get; set; }

    // Upvote count
    public int Up { get; set; }

    // Downvote count
    public int Down { get; set; }
}