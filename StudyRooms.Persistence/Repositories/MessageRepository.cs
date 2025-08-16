using StudyRooms.Application.Abstractions;
using StudyRooms.Domain.Entities;
using StudyRooms.Persistence.Contexts;
using StudyRooms.Persistence.Repositories.Generic;

namespace StudyRooms.Persistence.Repositories;

internal class MessageRepository : Repository<Message>, IMessageRepository
{
    public MessageRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
