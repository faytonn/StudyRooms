using Microsoft.AspNetCore.Http;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Application.Abstractions;

public interface IUserService
{
	Task<ApplicationUser> EnsureUserAsync(string email, string displayName);

	Task<ApplicationUser?> GetAsync(string userId);

	Task<string> UploadAvatarAsync(IFormFile avatarFile);
	Task<string> UpdateAvatarAsync(IFormFile avatarFile);
	Task<bool> DeleteAvatarAsync();
	Task<string?> GetMyAvatarUrlAsync();
}
