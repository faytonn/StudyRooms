using StudyRooms.Application.Abstractions.Generic;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Application.Abstractions;

public interface IMessageRepository : IRepository<Message>
{
}
