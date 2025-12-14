using Microsoft.AspNetCore.Identity;

namespace DiscussionApi.Models;

public class Comment
{
    // Comment ID
    public int Id { get; set; }

    // Topic this belongs to
    public int TopicId { get; set; }

    public Topic? Topic { get; set; }

    // Parent comment ID
    public int? ParentCommentId { get; set; }

    public Comment? ParentComment { get; set; }

    // Comment author
    public string? AuthorId { get; set; }

    public IdentityUser? Author { get; set; }

    // Comment text
    public string Content { get; set; } = string.Empty;

    // Creation time
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Flag status
    public bool IsFlagged { get; set; } = false;

    // Who flagged it
    public string? FlaggedByUserId { get; set; }

    // When flagged
    public DateTime? FlaggedAt { get; set; }

    // Comment votes
    public List<CommentVote> Votes { get; set; } = new();
}