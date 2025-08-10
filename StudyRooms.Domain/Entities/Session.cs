using StudyRooms.Domain.Entities.Common;
using StudyRooms.Domain.Entities.Enums;

namespace StudyRooms.Domain.Entities;

public sealed class Session : BaseEntity
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = default!;
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;
    public SessionKind Kind { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}
