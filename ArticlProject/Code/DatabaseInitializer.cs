using ArticlProject.Core;
using ArticlProject.Data;
using ArticlProject.Data.SqlServerEF;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace ArticlProject.Code
{
    /// <summary>
    /// Development convenience (Database:AutoCreate = true): creates the database and both sets of
    /// tables on first run so the site works with a single click. For production use EF migrations
    /// instead and keep Database:AutoCreate = false.
    /// </summary>
    public static class DatabaseInitializer
    {
        public static void Initialize(IServiceProvider services, IConfiguration configuration, ILogger logger)
        {
            if (!configuration.GetValue<bool>("Database:AutoCreate"))
            {
                return;
            }

            try
            {
                using var scope = services.CreateScope();

                // 1) Identity tables (also creates the database when it does not exist).
                var identity = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                identity.Database.EnsureCreated();

                // 2) Domain tables (Category, Author, AuthorPost) in the same database.
                var domain = scope.ServiceProvider.GetRequiredService<DBContext>();
                if (!DomainTablesExist(domain))
                {
                    var creator = domain.GetService<IRelationalDatabaseCreator>();
                    creator.CreateTables();
                    logger.LogInformation("Created the Category, Author and AuthorPost tables.");
                }

                // 3) Optional first administrator (only when Seed:AdminEmail / Seed:AdminPassword are set).
                SeedAdmin(scope.ServiceProvider, configuration, logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Automatic database creation failed. Check the DefaultConnection value.");
            }
        }

        /// <summary>
        /// Development convenience: creates a confirmed account with the "User" and "Admin" claims plus its
        /// Author row. Credentials come from configuration (Seed section) and are never hardcoded.
        /// </summary>
        private static void SeedAdmin(IServiceProvider services, IConfiguration configuration, ILogger logger)
        {
            var email = configuration["Seed:AdminEmail"];
            var password = configuration["Seed:AdminPassword"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var users = services.GetRequiredService<UserManager<IdentityUser>>();
            var authors = services.GetRequiredService<IDataHelper<Author>>();

            var user = users.FindByEmailAsync(email).GetAwaiter().GetResult();
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var created = users.CreateAsync(user, password).GetAwaiter().GetResult();
                if (!created.Succeeded)
                {
                    logger.LogError("Could not create the seed admin: {Errors}",
                        string.Join("; ", created.Errors.Select(e => e.Description)));
                    return;
                }
            }

            var claims = users.GetClaimsAsync(user).GetAwaiter().GetResult();
            if (!claims.Any(c => c.Type == "User" && c.Value == "User"))
            {
                users.AddClaimAsync(user, new Claim("User", "User")).GetAwaiter().GetResult();
            }
            if (!claims.Any(c => c.Type == "Admin" && c.Value == "Admin"))
            {
                users.AddClaimAsync(user, new Claim("Admin", "Admin")).GetAwaiter().GetResult();
            }

            if (!authors.GetDataByUser(user.Id).Any())
            {
                authors.Add(new Author { UserId = user.Id, UserName = email, FullName = "مدير الموقع" });
            }

            logger.LogInformation("Seed admin ready: {Email}", email);
        }

        private static bool DomainTablesExist(DBContext domain)
        {
            try
            {
                _ = domain.Category.AsNoTracking().Any();
                _ = domain.Author.AsNoTracking().Any();
                _ = domain.AuthorPost.AsNoTracking().Any();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
