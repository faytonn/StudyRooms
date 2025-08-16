namespace StudyRooms.Application.DTOs.Room;

public class UpdateRoomDto
{
    public string Name { get; set; } = null!;
    public bool IsPrivate { get; set; }
    public string? BannerUrl { get; set; }
    public int FocusMinutes { get; set; }
    public int ShortBreakMinutes { get; set; }
    public int LongBreakMinutes { get; set; }
    public int CyclesBeforeLongBreak { get; set; }
}
