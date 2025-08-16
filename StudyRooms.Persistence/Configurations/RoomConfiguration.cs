using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Persistence.Configurations;

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable(nameof(Room));

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(x => x.OwnerId)
            .IsRequired();

        builder.Property(x => x.BannerUrl)
            .HasMaxLength(500);

        builder.Property(x => x.FocusMinutes)
            .IsRequired()
            .HasDefaultValue(25);

        builder.Property(x => x.ShortBreakMinutes)
            .IsRequired()
            .HasDefaultValue(5);

        builder.Property(x => x.LongBreakMinutes)
            .IsRequired()
            .HasDefaultValue(15);

        builder.Property(x => x.CyclesBeforeLongBreak)
            .IsRequired()
            .HasDefaultValue(4);

        builder.Property(x => x.AzureGroupCallId)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.AzureGroupCallId).IsUnique();

        builder.HasOne(x => x.Owner)
            .WithMany()
            .HasForeignKey(x => x.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
