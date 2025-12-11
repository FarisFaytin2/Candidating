using Microsoft.EntityFrameworkCore;
using UsersAPIDownload.Models;
using System.Collections.Generic;
using System.Net;
using System.Reflection.Emit;

namespace UsersAPIDownload.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Address> Addresses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired(false);
                entity.Property(e => e.Username).HasMaxLength(100).IsRequired(false);
                entity.Property(e => e.Password).HasMaxLength(200).IsRequired(false);
                entity.Property(e => e.Email).HasMaxLength(200).IsRequired(false);
                entity.Property(e => e.Phone).HasMaxLength(30).IsRequired(false);
                entity.Property(e => e.Website).HasColumnType("nvarchar(max)");
                entity.Property(e => e.Note).HasColumnType("nvarchar(max)");
                entity.Property(e => e.IsActive).HasColumnType("tinyint");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<Address>(entity =>
            {
                entity.Property(e => e.Street).HasMaxLength(100);
                entity.Property(e => e.Suite).HasMaxLength(100);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Zipcode).HasMaxLength(10);

                entity.Property(e => e.Lat)
                      .HasColumnType("float")        
                      .IsRequired(false);

                entity.Property(e => e.Lng)
                      .HasColumnType("float")       
                      .IsRequired(false);

                entity.HasOne(a => a.User)
                      .WithMany(u => u.Addresses)
                      .HasForeignKey(a => a.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}