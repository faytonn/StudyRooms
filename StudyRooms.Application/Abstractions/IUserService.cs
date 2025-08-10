using StudyRooms.Domain.Entities;

namespace StudyRooms.Application.Abstractions;

public interface IUserService
{
    Task<User> EnsureUserAsync(string email, string displayName);

    Task<User?> GetAsync(Guid userId);
}
