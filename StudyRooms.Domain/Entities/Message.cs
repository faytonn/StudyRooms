using StudyRooms.Domain.Entities.Common;

namespace StudyRooms.Domain.Entities;

public sealed class Message : BaseEntity, IHasUpdatedAt, ISoftDelete
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;

    public string Body { get; set; } = null!;



    //implemented interfaces
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
