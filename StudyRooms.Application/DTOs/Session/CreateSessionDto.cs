using StudyRooms.Domain.Enums;

namespace StudyRooms.Application.DTOs.Session;

public class CreateSessionDto
{
    public SessionKind Kind { get; set; }
    public int PlannedDurationMinutes { get; set; }
    public Guid RoomId { get; set; }
}
