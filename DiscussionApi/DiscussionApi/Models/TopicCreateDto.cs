namespace DiscussionApi.Models;

// Payload for creating a new topic
public class TopicCreateDto
{
    // Topic title
    public string Title { get; set; } = string.Empty;

    // Topic description
    public string? Description { get; set; }
}