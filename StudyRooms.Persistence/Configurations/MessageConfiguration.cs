using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Persistence.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable(nameof(Message));
        
        builder.Property(x => x.Body)
            .IsRequired()
            .HasMaxLength(4000);

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.HasOne(x => x.Room)
            .WithMany(r => r.Messages)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Messages)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
