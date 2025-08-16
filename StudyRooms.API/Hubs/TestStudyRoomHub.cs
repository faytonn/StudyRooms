using Microsoft.AspNetCore.SignalR;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.DTOs.SignalR;
using System.Collections.Concurrent;

namespace StudyRooms.API.Hubs;

public class TestStudyRoomHub : Hub
{
    private readonly ILogger<TestStudyRoomHub> _logger;
    
    // Track user connections per room
    private static readonly ConcurrentDictionary<string, HashSet<Guid>> _userRooms = new();
    private static readonly ConcurrentDictionary<Guid, HashSet<string>> _roomUsers = new();

    public TestStudyRoomHub(ILogger<TestStudyRoomHub> logger)
    {
        _logger = logger;
    }

    public async Task JoinRoom(Guid roomId)
    {
        try
        {
            var userId = Context.ConnectionId; // Use connection ID as user ID for testing
            var userName = $"TestUser_{userId[..8]}"; // Short user name for testing

            // Add to SignalR group
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Room_{roomId}");

            // Track user-room relationship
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

            // Notify other room members
            var presenceDto = new PresenceDto
            {
                RoomId = roomId,
                UserId = userId,
                UserName = userName,
                IsOnline = true,
                UpdatedAt = DateTime.UtcNow
            };

            await Clients.OthersInGroup($"Room_{roomId}").SendAsync("UserJoined", presenceDto);
            await Clients.Caller.SendAsync("JoinedRoom", $"Successfully joined room {roomId}");
            
            _logger.LogInformation("Test user {UserId} joined room {RoomId}", userId, roomId);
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
            var userId = Context.ConnectionId;
            var userName = $"TestUser_{userId[..8]}";

            // Remove from SignalR group
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Room_{roomId}");

            // Update tracking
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

            // Notify other room members
            var presenceDto = new PresenceDto
            {
                RoomId = roomId,
                UserId = userId,
                UserName = userName,
                IsOnline = false,
                UpdatedAt = DateTime.UtcNow
            };

            await Clients.OthersInGroup($"Room_{roomId}").SendAsync("UserLeft", presenceDto);
            await Clients.Caller.SendAsync("LeftRoom", $"Successfully left room {roomId}");
            
            _logger.LogInformation("Test user {UserId} left room {RoomId}", userId, roomId);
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
            var userId = Context.ConnectionId;
            var userName = $"TestUser_{userId[..8]}";
            
            if (string.IsNullOrWhiteSpace(message))
                return;

            // Verify user is in the room
            if (!_userRooms.TryGetValue(userId, out var userRooms) || !userRooms.Contains(roomId))
            {
                await Clients.Caller.SendAsync("Error", "You must join the room first");
                return;
            }

            // Create message DTO
            var messageDto = new ChatMessageDto
            {
                RoomId = roomId,
                MessageId = Guid.NewGuid(),
                SenderName = userName,
                SenderId = userId,
                Message = message.Trim(),
                SentAt = DateTime.UtcNow
            };

            // Broadcast to room members
            await Clients.Group($"Room_{roomId}").SendAsync("ReceiveMessage", messageDto);
            
            _logger.LogInformation("Message sent by test user {UserId} in room {RoomId}", userId, roomId);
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
            var userId = Context.ConnectionId;
            var userName = $"TestUser_{userId[..8]}";

            // Verify user is in the room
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
            
            _logger.LogInformation("Session started by test user {UserId} in room {RoomId}", userId, roomId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting session in room {RoomId}", roomId);
            await Clients.Caller.SendAsync("Error", "Failed to start session");
        }
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            var userId = Context.ConnectionId;
            if (_userRooms.TryGetValue(userId, out var userRooms))
            {
                var userName = $"TestUser_{userId[..8]}";
                
                // Notify all rooms the user was in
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
                    
                    // Clean up tracking
                    if (_roomUsers.TryGetValue(roomId, out var roomUsers))
                    {
                        roomUsers.Remove(userId);
                        if (!roomUsers.Any())
                            _roomUsers.TryRemove(roomId, out _);
                    }
                }

                _userRooms.TryRemove(userId, out _);
            }

            _logger.LogInformation("Test user {UserId} disconnected", userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling test user disconnection");
        }

        await base.OnDisconnectedAsync(exception);
    }

    // Helper method to get online users in a room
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
                    UserName = $"TestUser_{userId[..8]}",
                    IsOnline = true,
                    UpdatedAt = DateTime.UtcNow
                }).ToList();

                await Clients.Caller.SendAsync("OnlineUsers", onlineUsers);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting online users for room {RoomId}", roomId);
        }
    }
}
