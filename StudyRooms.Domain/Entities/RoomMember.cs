using StudyRooms.Domain.Enums;

namespace StudyRooms.Domain.Entities;

public sealed class RoomMember 
{
    public Guid RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!; 

    public RoomRole Role { get; set; } = RoomRole.Member;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
