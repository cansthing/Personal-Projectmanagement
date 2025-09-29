using Microsoft.EntityFrameworkCore;
using Projectmanagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projectmanagement.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Tag> Tags => Set<Tag>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Add this constructor for design-time support
        public AppDbContext() : base(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Projectmanager;Trusted_Connection=True;MultipleActiveResultSets=true")
            .Options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Tags)
                .WithMany(t => t.Projects);


            modelBuilder.Entity<Category>()
                .HasMany(c => c.Projects)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .IsRequired() // Projekt muss immer eine Kategorie haben
                .OnDelete(DeleteBehavior.Cascade); // oder Restrict, wenn du Löschen verhindern willst



            base.OnModelCreating(modelBuilder);
        }
    }
}
