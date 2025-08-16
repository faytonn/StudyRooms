namespace StudyRooms.Application.DTOs.SignalR;

public class PresenceDto
{
    public Guid RoomId { get; set; }
    public string UserId { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public bool IsOnline { get; set; }
    public DateTime UpdatedAt { get; set; }
}
