using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.DTOs.SignalR;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace StudyRooms.API.Hubs;

[Authorize]
public class StudyRoomHub : Hub
{
    private readonly IRoomMemberRepository _roomMemberRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly ILogger<StudyRoomHub> _logger;
    
    // gpt said this is used to track user connections per room
    private static readonly ConcurrentDictionary<string, HashSet<Guid>> _userRooms = new();
    private static readonly ConcurrentDictionary<Guid, HashSet<string>> _roomUsers = new();

    public StudyRoomHub(
        IRoomMemberRepository roomMemberRepository,
        IMessageRepository messageRepository,
        ISessionRepository sessionRepository,
        ILogger<StudyRoomHub> logger)
    {
        _roomMemberRepository = roomMemberRepository;
        _messageRepository = messageRepository;
        _sessionRepository = sessionRepository;
        _logger = logger;
    }

    public async Task JoinRoom(Guid roomId)
    {
        try
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("User attempted to join room without valid authentication");
                return;
            }

            var isMember = await _roomMemberRepository.IsUserMemberOfRoomAsync(userId, roomId);
            if (!isMember)
            {
                _logger.LogWarning("User {UserId} attempted to join room {RoomId} without membership", userId, roomId);
                await Clients.Caller.SendAsync("Error", "You are not a member of this room");
                return;
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomId}");

            _userRooms.AddOrUpdate(userId, new HashSet<Guid> { roomId }, (key, rooms) =>
            {
                rooms.Add(roomId);
                return rooms;
            });

            _roomUsers.AddOrUpdate(roomId, new HashSet<string> { userId }, (key, users) =>
            {
                users.Add(userId);
                return users;
            });

            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown User";
            var presenceDto = new PresenceDto
            {
                RoomId = roomId,
                UserId = userId,
                UserName = userName,
                IsOnline = true,
                UpdatedAt = DateTime.UtcNow
            };

            await Clients.OthersInGroup($"Room_{roomId}").SendAsync("UserJoined", presenceDto);
            
            _logger.LogInformation("User {UserId} joined room {RoomId}", userId, roomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error joining room {RoomId}", roomId);
            await Clients.Caller.SendAsync("Error", "Failed to join room");
        }
    }

    public async Task LeaveRoom(Guid roomId)
    {
        try
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return;

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Room_{roomId}");

            if (_userRooms.TryGetValue(userId, out var userRooms))
            {
                userRooms.Remove(roomId);
                if (!userRooms.Any())
                    _userRooms.TryRemove(userId, out _);
            }

            if (_roomUsers.TryGetValue(roomId, out var roomUsers))
            {
                roomUsers.Remove(userId);
                if (!roomUsers.Any())
                    _roomUsers.TryRemove(roomId, out _);
            }

            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown User";
            var presenceDto = new PresenceDto
            {
                RoomId = roomId,
                UserId = userId,
                UserName = userName,
                IsOnline = false,
                UpdatedAt = DateTime.UtcNow
            };

            await Clients.OthersInGroup($"Room_{roomId}").SendAsync("UserLeft", presenceDto);
            
            _logger.LogInformation("User {UserId} left room {RoomId}", userId, roomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error leaving room {RoomId}", roomId);
        }
    }

    public async Task SendMessage(Guid roomId, string message)
    {
        try
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown User";
            
            if (string.IsNullOrEmpty(userId) || string.IsNullOrWhiteSpace(message))
                return;

            if (!_userRooms.TryGetValue(userId, out var userRooms) || !userRooms.Contains(roomId))
            {
                await Clients.Caller.SendAsync("Error", "You must join the room first");
                return;
            }

            var messageDto = new ChatMessageDto
            {
                RoomId = roomId,
                MessageId = Guid.NewGuid(),
                SenderName = userName,
                SenderId = userId,
                Message = message.Trim(),
                SentAt = DateTime.UtcNow
            };

            await Clients.Group($"Room_{roomId}").SendAsync("ReceiveMessage", messageDto);
            
            _logger.LogInformation("Message sent by {UserId} in room {RoomId}", userId, roomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to room {RoomId}", roomId);
            await Clients.Caller.SendAsync("Error", "Failed to send message");
        }
    }

    public async Task StartSession(Guid roomId, string sessionKind, int durationMinutes)
    {
        try
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown User";
            
            if (string.IsNullOrEmpty(userId))
                return;

            if (!_userRooms.TryGetValue(userId, out var userRooms) || !userRooms.Contains(roomId))
            {
                await Clients.Caller.SendAsync("Error", "You must join the room first");
                return;
            }

            var sessionUpdate = new SessionUpdateDto
            {
                RoomId = roomId,
                SessionId = Guid.NewGuid(),
                UserId = userId,
                UserName = userName,
                Kind = Enum.Parse<Domain.Enums.SessionKind>(sessionKind),
                Status = "Started",
                RemainingSeconds = durationMinutes * 60,
                PlannedDurationMinutes = durationMinutes,
                UpdatedAt = DateTime.UtcNow
            };

            await Clients.Group($"Room_{roomId}").SendAsync("SessionUpdate", sessionUpdate);
            
            _logger.LogInformation("Session started by {UserId} in room {RoomId}", userId, roomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting session in room {RoomId}", roomId);
            await Clients.Caller.SendAsync("Error", "Failed to start session");
        }
    }

    public async Task PauseSession(Guid roomId, Guid sessionId)
    {
        await UpdateSessionStatus(roomId, sessionId, "Paused");
    }

    public async Task ResumeSession(Guid roomId, Guid sessionId)
    {
        await UpdateSessionStatus(roomId, sessionId, "Resumed");
    }

    public async Task EndSession(Guid roomId, Guid sessionId)
    {
        await UpdateSessionStatus(roomId, sessionId, "Ended");
    }

    private async Task UpdateSessionStatus(Guid roomId, Guid sessionId, string status)
    {
        try
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown User";
            
            if (string.IsNullOrEmpty(userId))
                return;

            var sessionUpdate = new SessionUpdateDto
            {
                RoomId = roomId,
                SessionId = sessionId,
                UserId = userId,
                UserName = userName,
                Status = status,
                UpdatedAt = DateTime.UtcNow
            };

            await Clients.Group($"Room_{roomId}").SendAsync("SessionUpdate", sessionUpdate);
            
            _logger.LogInformation("Session {SessionId} {Status} by {UserId} in room {RoomId}", sessionId, status, userId, roomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating session {SessionId} status to {Status}", sessionId, status);
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId) && _userRooms.TryGetValue(userId, out var userRooms))
            {
                var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown User";
                
                foreach (var roomId in userRooms.ToList())
                {
                    var presenceDto = new PresenceDto
                    {
                        RoomId = roomId,
                        UserId = userId,
                        UserName = userName,
                        IsOnline = false,
                        UpdatedAt = DateTime.UtcNow
                    };

                    await Clients.Group($"Room_{roomId}").SendAsync("UserLeft", presenceDto);
                    
                    if (_roomUsers.TryGetValue(roomId, out var roomUsers))
                    {
                        roomUsers.Remove(userId);
                        if (!roomUsers.Any())
                            _roomUsers.TryRemove(roomId, out _);
                    }
                }

                _userRooms.TryRemove(userId, out _);
            }

            _logger.LogInformation("User {UserId} disconnected", userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling user disconnection");
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task GetOnlineUsers(Guid roomId)
    {
        try
        {
            if (_roomUsers.TryGetValue(roomId, out var users))
            {
                var onlineUsers = users.Select(userId => new PresenceDto
                {
                    RoomId = roomId,
                    UserId = userId,
                    UserName = "User", // need to fetch actual names from database
                    IsOnline = true,
                    UpdatedAt = DateTime.UtcNow
                }).ToList();

                await Clients.Caller.SendAsync("OnlineUsers", onlineUsers);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error getting online users for room {roomId}", roomId);
        }
    }
}
