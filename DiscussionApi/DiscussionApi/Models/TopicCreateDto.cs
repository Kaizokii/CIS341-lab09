namespace DiscussionApi.Models;

// Payload for creating a new topic
public class TopicCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}