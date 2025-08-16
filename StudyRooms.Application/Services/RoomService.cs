using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using StudyRooms.Application.Abstractions;
using StudyRooms.Application.DTOs.Room;
using StudyRooms.Application.Exceptions;
using StudyRooms.Domain.Entities;
using StudyRooms.Domain.Enums;
using System.Security.Claims;

namespace StudyRooms.Application.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IRoomMemberRepository _roomMemberRepository;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly UserManager<ApplicationUser> _userManager;

    public RoomService(
        IRoomRepository roomRepository,
        IRoomMemberRepository roomMemberRepository,
        IMapper mapper,
        IHttpContextAccessor httpContextAccessor,
        UserManager<ApplicationUser> userManager)
    {
        _roomRepository = roomRepository;
        _roomMemberRepository = roomMemberRepository;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;
        _userManager = userManager;
    }

    public async Task<RoomDto> CreateAsync(CreateRoomDto createDto)
    {
        var userId = GetCurrentUserId();
        
        var room = _mapper.Map<Room>(createDto);
        room.OwnerId = userId;

        await _roomRepository.AddAsync(room);
        await _roomRepository.SaveChangesAsync();

        // Add owner as member with Owner role
        var ownerMember = new RoomMember
        {
            RoomId = room.Id,
            UserId = userId,
            Role = RoomRole.Owner,
            JoinedAt = DateTime.UtcNow
        };

        await _roomMemberRepository.AddAsync(ownerMember);
        await _roomMemberRepository.SaveChangesAsync();

        var roomWithDetails = await _roomRepository.GetWithDetailsAsync(room.Id);
        return _mapper.Map<RoomDto>(roomWithDetails);
    }

    public async Task<RoomDto> GetByIdAsync(Guid id)
    {
        var room = await _roomRepository.GetWithDetailsAsync(id);
        if (room == null)
            throw new NotFoundException($"Room with id {id} not found");

        return _mapper.Map<RoomDto>(room);
    }

    public async Task<IEnumerable<RoomDto>> GetAllAsync()
    {
        var rooms = await _roomRepository.GetAllWithDetailsAsync();
        return _mapper.Map<IEnumerable<RoomDto>>(rooms);
    }

    public async Task<RoomDto> UpdateAsync(Guid id, UpdateRoomDto updateDto)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null)
            throw new NotFoundException($"Room with id {id} not found");

        var userId = GetCurrentUserId();
        if (room.OwnerId != userId)
            throw new ForbiddenException("Only room owner can update the room");

        _mapper.Map(updateDto, room);
        room.UpdatedAt = DateTime.UtcNow;

        await _roomRepository.SaveChangesAsync();

        var updatedRoom = await _roomRepository.GetWithDetailsAsync(id);
        return _mapper.Map<RoomDto>(updatedRoom);
    }

    public async Task DeleteAsync(Guid id)
    {
        var room = await _roomRepository.GetByIdAsync(id);
        if (room == null)
            throw new NotFoundException($"Room with id {id} not found");

        var userId = GetCurrentUserId();
        if (room.OwnerId != userId)
            throw new ForbiddenException("Only room owner can delete the room");

        _roomRepository.Remove(room);
        await _roomRepository.SaveChangesAsync();
    }

    public async Task<RoomDto> JoinRoomAsync(Guid roomId)
    {
        var userId = GetCurrentUserId();
        
        var room = await _roomRepository.GetWithDetailsAsync(roomId);
        if (room == null)
            throw new NotFoundException($"Room with id {roomId} not found");

        // Check if user is already a member
        var existingMember = await _roomMemberRepository.GetByRoomAndUserAsync(roomId, userId);
        if (existingMember != null)
            throw new ValidationException("User is already a member of this room");

        var member = new RoomMember
        {
            RoomId = roomId,
            UserId = userId,
            Role = RoomRole.Member,
            JoinedAt = DateTime.UtcNow
        };

        await _roomMemberRepository.AddAsync(member);
        await _roomMemberRepository.SaveChangesAsync();

        var updatedRoom = await _roomRepository.GetWithDetailsAsync(roomId);
        return _mapper.Map<RoomDto>(updatedRoom);
    }

    public async Task LeaveRoomAsync(Guid roomId)
    {
        var userId = GetCurrentUserId();
        
        var room = await _roomRepository.GetByIdAsync(roomId);
        if (room == null)
            throw new NotFoundException($"Room with id {roomId} not found");

        if (room.OwnerId == userId)
            throw new ValidationException("Room owner cannot leave the room. Transfer ownership or delete the room instead.");

        var member = await _roomMemberRepository.GetByRoomAndUserAsync(roomId, userId);
        if (member == null)
            throw new NotFoundException("User is not a member of this room");

        _roomMemberRepository.Remove(member);
        await _roomMemberRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<RoomDto>> GetUserRoomsAsync()
    {
        var userId = GetCurrentUserId();
        var rooms = await _roomRepository.GetUserRoomsAsync(userId);
        return _mapper.Map<IEnumerable<RoomDto>>(rooms);
    }

    private string GetCurrentUserId()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            throw new UnauthorizedAccessException("User not authenticated");
        
        return userId;
    }
}
