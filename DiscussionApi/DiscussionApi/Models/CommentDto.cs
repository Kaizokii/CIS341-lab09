namespace DiscussionApi.Models;

public class CommentDto
{
    public int Id { get; set; }

    public int TopicId { get; set; }

    public string AuthorId { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public int Up { get; set; }

    public int Down { get; set; }
}