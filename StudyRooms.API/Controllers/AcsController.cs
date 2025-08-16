using Microsoft.AspNetCore.Mvc;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.DTOs.Communication;

namespace StudyRooms.API.Controllers;

[ApiController]
[Route("api/acs")]
public class AcsController : ControllerBase
{
    private readonly ICommunicationService _comm;

    public AcsController(ICommunicationService comm) => _comm = comm;

    [HttpPost("join")]
    public async Task<ActionResult<UserTokenResponse>> Join([FromBody] JoinRoomRequest req)
    {
        try
        {
            var result = await _comm.IssueUserTokenForRoomAsync(req.ApplicationUserId, req.RoomId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
