namespace StudyRooms.Application.DTOs.Communication;

public class VideoCallRequest
{
    public Guid RoomId { get; set; }
    public string UserId { get; set; } = null!;
}
