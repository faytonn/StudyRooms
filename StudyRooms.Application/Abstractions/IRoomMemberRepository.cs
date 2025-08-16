using StudyRooms.Application.Abstractions.Generic;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Application.Abstractions;

public interface IRoomMemberRepository : IRepository<RoomMember>
{
    Task<RoomMember?> GetByRoomAndUserAsync(Guid roomId, string userId);
    Task<bool> IsUserMemberOfRoomAsync(string userId, Guid roomId);
}
