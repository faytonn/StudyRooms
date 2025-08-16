using Microsoft.AspNetCore.SignalR;
using StudyRooms.Application.Abstractions.External;
using StudyRooms.Application.DTOs.SignalR;

namespace StudyRooms.Application.Services;

public class SignalRService<THub> : ISignalRService where THub : Hub
{
    private readonly IHubContext<THub> _hubContext;

    public SignalRService(IHubContext<THub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task BroadcastMessageAsync(ChatMessageDto message)
    {
        await _hubContext.Clients.Group($"Room_{message.RoomId}")
            .SendAsync("ReceiveMessage", message);
    }

    public async Task BroadcastSessionUpdateAsync(SessionUpdateDto sessionUpdate)
    {
        await _hubContext.Clients.Group($"Room_{sessionUpdate.RoomId}")
            .SendAsync("SessionUpdate", sessionUpdate);
    }

    public async Task BroadcastUserJoinedAsync(PresenceDto presence)
    {
        await _hubContext.Clients.Group($"Room_{presence.RoomId}")
            .SendAsync("UserJoined", presence);
    }

    public async Task BroadcastUserLeftAsync(PresenceDto presence)
    {
        await _hubContext.Clients.Group($"Room_{presence.RoomId}")
            .SendAsync("UserLeft", presence);
    }

    public async Task BroadcastPresenceUpdateAsync(PresenceDto presence)
    {
        await _hubContext.Clients.Group($"Room_{presence.RoomId}")
            .SendAsync("PresenceUpdate", presence);
    }

    public async Task BroadcastRoomUpdateAsync(RoomUpdateDto roomUpdate)
    {
        await _hubContext.Clients.Group($"Room_{roomUpdate.RoomId}")
            .SendAsync("RoomUpdate", roomUpdate);
    }

    public async Task NotifyRoomMembersAsync(Guid roomId, string eventType, object data)
    {
        await _hubContext.Clients.Group($"Room_{roomId}")
            .SendAsync(eventType, data);
    }

    public async Task SendToUserAsync(string userId, string method, object data)
    {
        await _hubContext.Clients.User(userId)
            .SendAsync(method, data);
    }

    public async Task SendToRoomAsync(Guid roomId, string method, object data)
    {
        await _hubContext.Clients.Group($"Room_{roomId}")
            .SendAsync(method, data);
    }
}
