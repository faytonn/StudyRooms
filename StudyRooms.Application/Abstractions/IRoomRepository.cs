using StudyRooms.Application.Abstractions.Generic;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Application.Abstractions;

public interface IRoomRepository : IRepository<Room>
{
    Task<Room?> GetByIdAsync(Guid id);
    Task<Room?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<Room>> GetAllWithDetailsAsync();
    Task<IEnumerable<Room>> GetUserRoomsAsync(string userId);
}
