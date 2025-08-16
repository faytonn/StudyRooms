using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyRooms.Domain.Entities;
using StudyRooms.Domain.Enums;

namespace StudyRooms.Persistence.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable(nameof(Session));

        builder.Property(x => x.Kind)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.StartedAt)
            .IsRequired();

        builder.Property(x => x.EndedAt);

        builder.Property(x => x.PlannedDurationMinutes)
            .IsRequired();

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.HasOne(x => x.Room)
            .WithMany(r => r.Sessions)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Sessions)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
