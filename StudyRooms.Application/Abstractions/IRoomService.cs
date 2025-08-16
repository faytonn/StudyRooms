using StudyRooms.Application.DTOs.Room;

namespace StudyRooms.Application.Abstractions;

public interface IRoomService
{
    Task<RoomDto> CreateAsync(CreateRoomDto createDto);
    Task<RoomDto> GetByIdAsync(Guid id);
    Task<IEnumerable<RoomDto>> GetAllAsync();
    Task<RoomDto> UpdateAsync(Guid id, UpdateRoomDto updateDto);
    Task DeleteAsync(Guid id);
    Task<RoomDto> JoinRoomAsync(Guid roomId);
    Task LeaveRoomAsync(Guid roomId);
    Task<IEnumerable<RoomDto>> GetUserRoomsAsync();
}
