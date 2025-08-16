using StudyRooms.Domain.Entities.Common;

namespace StudyRooms.Domain.Entities;

public sealed class CommunicationUser : BaseEntity
{
    public string AzureCommunicationUserId { get; set; } = null!;
    public string ApplicationUserId { get; set; } = null!;
    public ApplicationUser ApplicationUser { get; set; } = null!;
}
