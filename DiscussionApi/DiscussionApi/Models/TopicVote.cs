using Microsoft.AspNetCore.Identity;

namespace DiscussionApi.Models;

// Vote on a topic
public class TopicVote
{
    // Vote ID
    public int Id { get; set; }

    // Related topic ID
    public int TopicId { get; set; }

    public Topic? Topic { get; set; }

    // Voting user ID
    public string UserId { get; set; } = string.Empty;

    public IdentityUser? User { get; set; }

    // True means upvote
    public bool IsUpvote { get; set; }
}