namespace StudyRooms.Application.DTOs.SignalR;

public class ChatMessageDto
{
    public Guid RoomId { get; set; }
    public Guid MessageId { get; set; }
    public string SenderName { get; set; } = null!;
    public string SenderId { get; set; } = null!;
    public string Message { get; set; } = null!;
    public DateTime SentAt { get; set; }
}
