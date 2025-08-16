namespace StudyRooms.Application.DTOs.Room;

public class CreateRoomDto
{
    public string Name { get; set; } = null!;
    public bool IsPrivate { get; set; } = false;
    public string? BannerUrl { get; set; }
    public int FocusMinutes { get; set; } = 25;
    public int ShortBreakMinutes { get; set; } = 5;
    public int LongBreakMinutes { get; set; } = 15;
    public int CyclesBeforeLongBreak { get; set; } = 4;
}
