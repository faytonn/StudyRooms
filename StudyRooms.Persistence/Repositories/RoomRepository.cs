using Microsoft.EntityFrameworkCore;
using StudyRooms.Application.Abstractions;
using StudyRooms.Domain.Entities;
using StudyRooms.Persistence.Contexts;
using StudyRooms.Persistence.Repositories.Generic;

namespace StudyRooms.Persistence.Repositories;

internal class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Room?> GetByIdAsync(Guid id)
    {
        return await _context.Rooms.FindAsync(id);
    }

    public async Task<Room?> GetWithDetailsAsync(Guid id)
    {
        return await _context.Rooms
            .Include(r => r.Owner)
            .Include(r => r.Members)
                .ThenInclude(m => m.User)
            .Include(r => r.Sessions.Where(s => !s.IsDeleted))
            .Include(r => r.Messages.Where(m => !m.IsDeleted))
                .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Room>> GetAllWithDetailsAsync()
    {
        return await _context.Rooms
            .Include(r => r.Owner)
            .Include(r => r.Members)
                .ThenInclude(m => m.User)
            .Include(r => r.Sessions.Where(s => !s.IsDeleted))
            .ToListAsync();
    }

    public async Task<IEnumerable<Room>> GetUserRoomsAsync(string userId)
    {
        return await _context.Rooms
            .Include(r => r.Owner)
            .Include(r => r.Members)
                .ThenInclude(m => m.User)
            .Include(r => r.Sessions.Where(s => !s.IsDeleted))
            .Where(r => r.Members.Any(m => m.UserId == userId))
            .ToListAsync();
    }
}
