using StudyRooms.Domain.Entities.Common;
using StudyRooms.Domain.Enums;

namespace StudyRooms.Domain.Entities;

public sealed class Session : BaseEntity, ISoftDelete
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;

    public SessionKind Kind { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int PlannedDurationMinutes { get; set; }
    public bool IsDeleted { get; set; }
}
