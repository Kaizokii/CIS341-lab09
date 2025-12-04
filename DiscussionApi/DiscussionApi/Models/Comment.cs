using Microsoft.AspNetCore.Identity;

namespace DiscussionApi.Models;

public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Author of the comment
    public string AuthorId { get; set; } = string.Empty;

    public IdentityUser? Author { get; set; }

    // Topic relation
    public int TopicId { get; set; }

    public Topic? Topic { get; set; }

    // Votes for this comment
    public List<CommentVote> Votes { get; set; } = new();
}