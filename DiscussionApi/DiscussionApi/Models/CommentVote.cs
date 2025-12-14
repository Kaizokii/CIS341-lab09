using Microsoft.AspNetCore.Identity;

namespace DiscussionApi.Models;

// Vote on a comment
public class CommentVote
{
    // Vote ID
    public int Id { get; set; }

    // Related comment ID
    public int CommentId { get; set; }

    public Comment? Comment { get; set; }

    // Voting user ID
    public string UserId { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }

    // True means upvote
    public bool IsUpvote { get; set; }
}