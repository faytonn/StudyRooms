using StudyRooms.Domain.Enums;

namespace StudyRooms.Application.DTOs.Session;

public class SessionDto
{
    public Guid Id { get; set; }
    public SessionKind Kind { get; set; }
    public int PlannedDurationMinutes { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive => EndedAt == null;
    public Guid RoomId { get; set; }
    public string RoomName { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public string? UserDisplayName { get; set; }
}
