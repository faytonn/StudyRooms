using StudyRooms.Application.DTOs.Communication;

namespace StudyRooms.Application.Abstractions;

public interface ICommunicationService
{
    Task<UserTokenResponse> IssueUserTokenForRoomAsync(string applicationUserId, string roomId);
}
