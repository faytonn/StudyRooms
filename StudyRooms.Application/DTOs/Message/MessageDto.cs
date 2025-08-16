namespace StudyRooms.Application.DTOs.Message;

public class MessageDto
{
    public Guid Id { get; set; }
    public string Body { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string UserId { get; set; } = null!;
    public string UserDisplayName { get; set; } = null!;
    public string? UserAvatarUrl { get; set; }
    public Guid RoomId { get; set; }
}
