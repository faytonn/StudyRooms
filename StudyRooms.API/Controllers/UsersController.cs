using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudyRooms.Application.Abstractions;

namespace StudyRooms.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
	private readonly IUserService _userService;
	private readonly ILogger<UsersController> _logger;

	public UsersController(IUserService userService, ILogger<UsersController> logger)
	{
		_userService = userService;
		_logger = logger;
	}

	[HttpPost("avatar")] 
	public async Task<ActionResult<string>> UploadAvatar([FromForm] IFormFile avatar)
	{
		if (avatar == null || avatar.Length == 0)
			return BadRequest("No file uploaded");

		try
		{
			var url = await _userService.UploadAvatarAsync(avatar);
			return Ok(url);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to upload avatar");
			return StatusCode(500, "An error occurred while processing your request");
		}
	}

	[HttpPut("avatar")] 
	public async Task<ActionResult<string>> UpdateAvatar([FromForm] IFormFile avatar)
	{
		if (avatar == null || avatar.Length == 0)
			return BadRequest("No file uploaded");

		try
		{
			var url = await _userService.UpdateAvatarAsync(avatar);
			return Ok(url);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to update avatar");
			return StatusCode(500, "An error occurred while processing your request");
		}
	}

	[HttpDelete("avatar")] 
	public async Task<IActionResult> DeleteAvatar()
	{
		try
		{
			var deleted = await _userService.DeleteAvatarAsync();
			if (!deleted)
				return NotFound();
			return NoContent();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to delete avatar");
			return StatusCode(500, "An error occurred while processing your request");
		}
	}

	[HttpGet("avatar")] 
	public async Task<ActionResult<string?>> GetMyAvatar()
	{
		try
		{
			var url = await _userService.GetMyAvatarUrlAsync();
			return Ok(url);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to get avatar");
			return StatusCode(500, "An error occurred while processing your request");
		}
	}
} 