using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudyRooms.Domain.Entities;

namespace StudyRooms.Persistence.Configurations;

public class CommunicationUserConfiguration : IEntityTypeConfiguration<CommunicationUser>
{
    public void Configure(EntityTypeBuilder<CommunicationUser> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ApplicationUserId).IsUnique();
        
        builder.Property(x => x.AzureCommunicationUserId).IsRequired();
        builder.Property(x => x.ApplicationUserId).IsRequired();

        builder.HasOne(x => x.ApplicationUser)
               .WithMany()
               .HasForeignKey(x => x.ApplicationUserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
