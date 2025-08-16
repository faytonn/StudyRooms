using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.Abstractions.External;
using StudyRooms.Application.Exceptions;
using StudyRooms.Domain.Entities;
using System.Security.Claims;

namespace StudyRooms.Application.Services
{
	public class UserService : IUserService
	{
		private readonly ICloudinaryService _cloudinaryService;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly UserManager<ApplicationUser> _userManager;

		public UserService(
			ICloudinaryService cloudinaryService,
			IHttpContextAccessor httpContextAccessor,
			UserManager<ApplicationUser> userManager)
		{
			_cloudinaryService = cloudinaryService;
			_httpContextAccessor = httpContextAccessor;
			_userManager = userManager;
		}

		public async Task<ApplicationUser> EnsureUserAsync(string email, string displayName)
		{
			var user = await _userManager.FindByEmailAsync(email);
			if (user != null)
			{
				return user;
			}

			user = new ApplicationUser
			{
				UserName = email,
				Email = email,
				DisplayName = displayName
			};

			var result = await _userManager.CreateAsync(user);
			if (!result.Succeeded)
			{
				throw new ValidationException("Failed to create user");
			}

			return user;
		}

		public async Task<ApplicationUser?> GetAsync(string userId)
		{
			return await _userManager.FindByIdAsync(userId);
		}

		public async Task<string> UploadAvatarAsync(IFormFile avatarFile)
		{
			var user = await GetCurrentUserAsync();
			if (user == null)
				throw new UnauthorizedAccessException("User not authenticated");

			if (!string.IsNullOrEmpty(user.AvatarUrl))
				throw new ValidationException("Avatar already exists. Use update instead.");

			var avatarUrl = await _cloudinaryService.FileCreateAsync(avatarFile);
			user.AvatarUrl = avatarUrl;

			await _userManager.UpdateAsync(user);
			return avatarUrl;
		}

		public async Task<string> UpdateAvatarAsync(IFormFile avatarFile)
		{
			var user = await GetCurrentUserAsync();
			if (user == null)
				throw new UnauthorizedAccessException("User not authenticated");

			if (!string.IsNullOrEmpty(user.AvatarUrl))
			{
				await _cloudinaryService.FileDeleteAsync(user.AvatarUrl);
			}

			var avatarUrl = await _cloudinaryService.FileCreateAsync(avatarFile);
			user.AvatarUrl = avatarUrl;

			await _userManager.UpdateAsync(user);
			return avatarUrl;
		}

		public async Task<bool> DeleteAvatarAsync()
		{
			var user = await GetCurrentUserAsync();
			if (user == null)
				throw new UnauthorizedAccessException("User not authenticated");

			if (string.IsNullOrEmpty(user.AvatarUrl))
				return false;

			var deleted = await _cloudinaryService.FileDeleteAsync(user.AvatarUrl);
			user.AvatarUrl = null;
			await _userManager.UpdateAsync(user);
			return deleted;
		}

		public async Task<string?> GetMyAvatarUrlAsync()
		{
			var user = await GetCurrentUserAsync();
			if (user == null)
				throw new UnauthorizedAccessException("User not authenticated");

			return user.AvatarUrl;
		}

		private async Task<ApplicationUser?> GetCurrentUserAsync()
		{
			var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				return null;

			return await _userManager.FindByIdAsync(userId);
		}
	}
}
