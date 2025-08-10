using StudyRooms.Domain.Entities.Common;

namespace StudyRooms.Domain.Entities;

public sealed class Message : BaseEntity, IHasUpdatedAt, ISoftDelete
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Body { get; set; } = null!;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
