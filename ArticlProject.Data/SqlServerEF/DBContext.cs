using ArticlProject.Core;
using Microsoft.EntityFrameworkCore;

namespace ArticlProject.Data.SqlServerEF
{
    /// <summary>Domain context (separate from the Identity ApplicationDbContext).</summary>
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }

        public DbSet<Category> Category { get; set; } = null!;
        public DbSet<Author> Author { get; set; } = null!;
        public DbSet<AuthorPost> AuthorPost { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().ToTable("Category");
            modelBuilder.Entity<Author>().ToTable("Author");
            modelBuilder.Entity<AuthorPost>().ToTable("AuthorPost");

            // NoAction on both foreign keys avoids SQL Server "multiple cascade paths" errors.
            modelBuilder.Entity<AuthorPost>()
                .HasOne(p => p.Author)
                .WithMany(a => a.AuthorPosts)
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<AuthorPost>()
                .HasOne(p => p.Category)
                .WithMany(c => c.AuthorPosts)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
