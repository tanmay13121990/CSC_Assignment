using Domain.Models;
using Microsoft.EntityFrameworkCore;
namespace CSC_Infrastructure.Data
{
    public class NotesDbContext : DbContext
    {
        public NotesDbContext(DbContextOptions<NotesDbContext> options) : base(options) { }

        public DbSet<Note> Notes => Set<Note>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Note>(b =>
            {
                b.HasKey(n => n.Id);
                b.Property(n => n.Title).HasMaxLength(250).IsRequired();
                b.Property(n => n.Body).HasMaxLength(4000);
                b.Property(n => n.CreatedAt).IsRequired();
            });
        }

    }
}
