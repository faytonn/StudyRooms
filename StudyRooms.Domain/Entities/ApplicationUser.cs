﻿﻿﻿using Microsoft.AspNetCore.Identity;
using StudyRooms.Domain.Entities.Common;

namespace StudyRooms.Domain.Entities;

public class ApplicationUser : IdentityUser, IHasUpdatedAt
{
    public string DisplayName { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<RoomMember> Rooms { get; set; } = new List<RoomMember>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
