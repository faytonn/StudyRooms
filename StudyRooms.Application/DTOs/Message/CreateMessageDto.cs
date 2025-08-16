namespace StudyRooms.Application.DTOs.Message;

public class CreateMessageDto
{
    public string Body { get; set; } = null!;
    public Guid RoomId { get; set; }
}
