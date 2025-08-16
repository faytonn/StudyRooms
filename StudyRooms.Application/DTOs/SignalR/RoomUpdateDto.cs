namespace StudyRooms.Application.DTOs.SignalR;

public class RoomUpdateDto
{
    public Guid RoomId { get; set; }
    public string UpdatedField { get; set; } = null!; 
    public object NewValue { get; set; } = null!;
    public string UpdatedBy { get; set; } = null!;
    public DateTime UpdatedAt { get; set; }
}
