using Microsoft.EntityFrameworkCore;
using StudyRooms.Application.Abstractions;
using StudyRooms.Domain.Entities;
using StudyRooms.Persistence.Contexts;
using StudyRooms.Persistence.Repositories.Generic;

namespace StudyRooms.Persistence.Repositories;

internal class RoomMemberRepository : Repository<RoomMember>, IRoomMemberRepository
{
    public RoomMemberRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<RoomMember?> GetByRoomAndUserAsync(Guid roomId, string userId)
    {
        return await _context.RoomMembers
            .Include(rm => rm.User)
            .Include(rm => rm.Room)
            .FirstOrDefaultAsync(rm => rm.RoomId == roomId && rm.UserId == userId);
    }

    public async Task<bool> IsUserMemberOfRoomAsync(string userId, Guid roomId)
    {
        return await _context.RoomMembers
            .AnyAsync(rm => rm.UserId == userId && rm.RoomId == roomId);
    }
}
