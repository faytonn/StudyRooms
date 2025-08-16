namespace StudyRooms.Application.DTOs.Room;

public class RoomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public bool IsPrivate { get; set; }
    public string OwnerId { get; set; } = null!;
    public string OwnerDisplayName { get; set; } = null!;
    public string? BannerUrl { get; set; }
    public int FocusMinutes { get; set; }
    public int ShortBreakMinutes { get; set; }
    public int LongBreakMinutes { get; set; }
    public int CyclesBeforeLongBreak { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int CurrentMemberCount { get; set; }
    public bool HasActiveSession { get; set; }
}
