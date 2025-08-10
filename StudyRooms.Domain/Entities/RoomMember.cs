using StudyRooms.Domain.Entities.Enums;

namespace StudyRooms.Domain.Entities;

public sealed class RoomMember 
{
    public Guid RoomId { get; set; }
    public Room? Room { get; set; }

    public Guid UserId { get; set; }
    public User? User { get; set; } 

    public RoomRole Role { get; set; } = RoomRole.Member;
    public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
}
