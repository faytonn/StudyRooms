using StudyRooms.Application.Abstractions;
using StudyRooms.Domain.Entities;
using StudyRooms.Persistence.Contexts;
using StudyRooms.Persistence.Repositories.Generic;

namespace StudyRooms.Persistence.Repositories;

internal class SessionRepository : Repository<Session>, ISessionRepository
{
    public SessionRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
