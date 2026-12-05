using ArticlProject.Core;
using ArticlProject.Data.SqlServerEF;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ArticlProject.Tests
{
    /// <summary>
    /// Creates an in-memory SQLite database that behaves like the real one
    /// (including foreign keys), so the repositories can be tested without SQL Server.
    /// </summary>
    internal sealed class TestDb : IDisposable
    {
        private readonly SqliteConnection connection;
        public DBContext Context { get; }

        public TestDb()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();
            using (var pragma = connection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }
            var options = new DbContextOptionsBuilder<DBContext>().UseSqlite(connection).Options;
            Context = new DBContext(options);
            Context.Database.EnsureCreated();
        }

        /// <summary>A context whose database can never be opened (used for the failure path).</summary>
        public static DBContext CreateUnreachable()
        {
            var options = new DbContextOptionsBuilder<DBContext>()
                .UseSqlite("Data Source=Z:/no_such_folder/none.db;Mode=ReadOnly")
                .Options;
            return new DBContext(options);
        }

        public static Category NewCategory(string name = "برمجة") => new Category { Name = name };

        public static Author NewAuthor(string userId = "user-1", string fullName = "أحمد محمد") => new Author
        {
            UserId = userId,
            UserName = userId + "@example.com",
            FullName = fullName
        };

        public static AuthorPost NewPost(int authorId, int categoryId, string userId = "user-1", string title = "عنوان المقالة") => new AuthorPost
        {
            UserId = userId,
            UserName = userId + "@example.com",
            FullName = "أحمد محمد",
            PostCategory = "برمجة",
            PostTitle = title,
            PostDescription = "نص المقالة",
            PostImageUrl = "image.jpg",
            AddedDate = DateTime.UtcNow,
            AuthorId = authorId,
            CategoryId = categoryId
        };

        public void Dispose()
        {
            Context.Dispose();
            connection.Dispose();
        }
    }
}
