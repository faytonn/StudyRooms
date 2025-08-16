using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyRooms.Domain.Entities;
using StudyRooms.Domain.Enums;

namespace StudyRooms.Persistence.Configurations;

public class RoomMemberConfiguration : IEntityTypeConfiguration<RoomMember>
{
    public void Configure(EntityTypeBuilder<RoomMember> builder)
    {
        builder.ToTable(nameof(RoomMember));

        builder.HasKey(x => new { x.RoomId, x.UserId });

        builder.Property(x => x.Role)
            .IsRequired()
            .HasDefaultValue(RoomRole.Member)
            .HasConversion<int>();

        builder.Property(x => x.JoinedAt)
            .IsRequired();

        builder.HasOne(x => x.Room)
            .WithMany(r => r.Members)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Rooms)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
