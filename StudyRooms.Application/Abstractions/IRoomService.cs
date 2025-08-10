using StudyRooms.Domain.Entities.Enums;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Application.Abstractions;

public interface IRoomService
{
    Task<Room?> GetAsync(Guid roomId);
    Task<List<Room>> ListAsync();

    Task<Room> CreateRoomAsync(Guid ownerId, string name, bool isPrivate);
    Task JoinRoomAsync(Guid roomId, Guid userId, RoomRole role = RoomRole.Member);

    Task<Message> PostMessageAsync(Guid roomId, Guid userId, string body);

    Task<Session> StartSessionAsync(Guid roomId, Guid userId, SessionKind kind);
    Task EndSessionAsync(Guid sessionId, DateTimeOffset? endedAt = null);
}
