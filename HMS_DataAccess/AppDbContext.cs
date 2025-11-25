using HMS_BusinessEntities.Entities.Security_Mgmt;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HMS_DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(p => p.UserId);
                b.Property(p => p.UserId).HasColumnType("bigint").ValueGeneratedOnAdd();
                b.Property(p => p.UserName).IsRequired().HasMaxLength(100);
                b.Property(p => p.Password).IsRequired().HasMaxLength(255);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
