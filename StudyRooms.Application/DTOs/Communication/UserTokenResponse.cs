namespace StudyRooms.Application.DTOs.Communication;

public class UserTokenResponse
{
    public string UserId { get; set; } = null!;
    public string Token { get; set; } = null!;
    public DateTimeOffset ExpiresOn { get; set; }
    public string GroupCallId { get; set; } = null!;
}
