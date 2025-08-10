using StudyRooms.Domain.Entities.Common;

namespace StudyRooms.Domain.Entities;

public sealed class User : BaseEntity
{
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public ICollection<RoomMember> Rooms { get; set; } = new List<RoomMember>();
}
