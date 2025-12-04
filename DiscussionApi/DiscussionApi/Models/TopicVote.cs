namespace DiscussionApi.Models;

public class TopicVote
{
    public int Id { get; set; }

    // Up = true, Down = false
    public bool IsUpvote { get; set; }

    // Who voted
    public string UserId { get; set; } = string.Empty;

    // Topic relation
    public int TopicId { get; set; }

    public Topic? Topic { get; set; }
}