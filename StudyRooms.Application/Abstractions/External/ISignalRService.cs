using StudyRooms.Application.DTOs.SignalR;

namespace StudyRooms.Application.Abstractions.External;

public interface ISignalRService
{
    // Chat messaging
    Task BroadcastMessageAsync(ChatMessageDto message);
    
    // Session management
    Task BroadcastSessionUpdateAsync(SessionUpdateDto sessionUpdate);
    
    // User presence
    Task BroadcastUserJoinedAsync(PresenceDto presence);
    Task BroadcastUserLeftAsync(PresenceDto presence);
    Task BroadcastPresenceUpdateAsync(PresenceDto presence);
    
    // Room updates
    Task BroadcastRoomUpdateAsync(RoomUpdateDto roomUpdate);
    
    // Room member notifications
    Task NotifyRoomMembersAsync(Guid roomId, string eventType, object data);
    
    // Send to specific user
    Task SendToUserAsync(string userId, string method, object data);
    
    // Send to specific room
    Task SendToRoomAsync(Guid roomId, string method, object data);
}
