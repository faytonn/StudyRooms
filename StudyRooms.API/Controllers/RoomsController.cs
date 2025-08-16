using Microsoft.AspNetCore.Mvc;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.DTOs.Room;

namespace StudyRooms.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _roomService;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(IRoomService roomService, ILogger<RoomsController> logger)
    {
        _roomService = roomService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRooms()
    {
        try
        {
            var rooms = await _roomService.GetAllAsync();
            return Ok(rooms);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting rooms");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetRoom(Guid id)
    {
        try
        {
            var room = await _roomService.GetByIdAsync(id);
            return Ok(room);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting room {RoomId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> CreateRoom(CreateRoomDto createRoomDto)
    {
        try
        {
            var room = await _roomService.CreateAsync(createRoomDto);
            return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating room");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RoomDto>> UpdateRoom(Guid id, UpdateRoomDto updateRoomDto)
    {
        try
        {
            var room = await _roomService.UpdateAsync(id, updateRoomDto);
            return Ok(room);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating room {RoomId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(Guid id)
    {
        try
        {
            await _roomService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting room {RoomId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpPost("{id}/join")]
    public async Task<ActionResult<RoomDto>> JoinRoom(Guid id)
    {
        try
        {
            var room = await _roomService.JoinRoomAsync(id);
            return Ok(room);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while joining room {RoomId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpPost("{id}/leave")]
    public async Task<ActionResult<RoomDto>> LeaveRoom(Guid id)
    {
        try
        {
            await _roomService.LeaveRoomAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while leaving room {RoomId}", id);
            return StatusCode(500, "An error occurred while processing your request");
        }
    }

    [HttpGet("my-rooms")]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetMyRooms()
    {
        try
        {
            var rooms = await _roomService.GetUserRoomsAsync();
            return Ok(rooms);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting user rooms");
            return StatusCode(500, "An error occurred while processing your request");
        }
    }
}
