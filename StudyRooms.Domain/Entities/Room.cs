using StudyRooms.Domain.Entities.Common;

namespace StudyRooms.Domain.Entities;

public sealed class Room : BaseEntity
{
    public string Name { get; set; } = null!;
    public bool IsPrivate { get; set; }
    public Guid OwnerId { get; set; }
    public string? BannerUrl { get; set; }

    public int FocusMinutes { get; set; } = 25;
    public int ShortBreakMinutes { get; set; } = 5;
    public int LongBreakMinutes { get; set; } = 15;
    public int CyclesBeforeLongBreak { get; set; } = 4;

    public ICollection<RoomMember> Members { get; set; } = new List<RoomMember>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
