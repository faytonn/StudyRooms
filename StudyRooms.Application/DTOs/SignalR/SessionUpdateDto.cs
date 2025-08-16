using StudyRooms.Domain.Enums;

namespace StudyRooms.Application.DTOs.SignalR;

public class SessionUpdateDto
{
    public Guid RoomId { get; set; }
    public Guid SessionId { get; set; }
    public string UserId { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public SessionKind Kind { get; set; }
    public string Status { get; set; } = null!; // "Started", "Paused", "Resumed", "Ended"
    public int RemainingSeconds { get; set; }
    public int PlannedDurationMinutes { get; set; }
    public DateTime UpdatedAt { get; set; }
}
