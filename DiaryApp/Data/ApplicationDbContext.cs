using System;
using Microsoft.EntityFrameworkCore;
using DiaryApp.Models;  

namespace DiaryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Seed data
            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry
                {
                    Id = 1,
                    Title = "First Entry",
                    Content = "This is my first diary entry.",
                    Created = new DateTime(2026, 1, 9, 0, 0, 0)
                },
                new DiaryEntry
                {
                    Id = 2,
                    Title = "Second Entry",
                    Content = "This is my second diary entry.",
                    Created = new DateTime(2026, 1, 9, 0, 0, 0)
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "Third Entry",
                    Content = "This is my third diary entry.",
                    Created = new DateTime(2026, 1, 9, 0, 0, 0)
                }
            );
        }
    }
}
