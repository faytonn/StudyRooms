namespace StudyRooms.Application.DTOs.Communication;

public class JoinRoomRequest
{
    public string RoomId { get; set; } = null!;
    public string ApplicationUserId { get; set; } = null!;
}
