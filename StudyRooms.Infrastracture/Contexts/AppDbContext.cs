using Microsoft.EntityFrameworkCore;
using StudyRooms.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyRooms.Infrastracture.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<RoomMember> RoomMembers => Set<RoomMember>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Session> Sessions => Set<Session>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>(e =>
            {
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.Email).HasMaxLength(256);
                e.Property(x => x.DisplayName).HasMaxLength(80);
            });

            b.Entity<Room>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(120);
            });

            // join table
            b.Entity<RoomMember>().HasKey(x => new { x.RoomId, x.UserId });
            b.Entity<RoomMember>()
                .HasOne(x => x.Room).WithMany(r => r.Members).HasForeignKey(x => x.RoomId);
            b.Entity<RoomMember>()
                .HasOne(x => x.User).WithMany(u => u.Rooms).HasForeignKey(x => x.UserId);

            base.OnModelCreating(b);
        }
    }
}
