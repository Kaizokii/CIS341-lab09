namespace DiscussionApi.Models;

public class CommentVote
{
    public int Id { get; set; }
    public bool IsUpvote { get; set; }

    public string UserId { get; set; } = string.Empty;

    public int CommentId { get; set; }
    public Comment? Comment { get; set; }
}