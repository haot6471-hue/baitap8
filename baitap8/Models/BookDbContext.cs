using Microsoft.EntityFrameworkCore;
using BookAPI.Models;

namespace BookAPI.Data
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình Price với precision 18,2
            modelBuilder.Entity<Book>(entity =>
            {
                entity.Property(e => e.Price)
                      .HasPrecision(18, 2)
                      .HasColumnType("decimal(18,2)");
            });
        }
    }
}