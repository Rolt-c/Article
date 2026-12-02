# Maqalati (مقالاتي) - Arabic RTL article publishing platform

ASP.NET Core (MVC + Razor Pages) - Entity Framework Core - SQL Server - Identity - Bootstrap 5.1 RTL - MSTest

## 1. Quick start (one click)

1. Install **Visual Studio 2022 (17.8+) or 2026** with the *ASP.NET and web development* workload.
   This includes **SQL Server LocalDB**, which the default connection string uses.
   Any .NET SDK from 8 upward works (the projects target `net8.0` and roll forward to newer runtimes).
2. Open `ArticlProject.sln`.
3. Set **ArticlProject** as the startup project and press **F5**.

In Development the database `DBArtical` and all tables (Identity + Category / Author / AuthorPost) are
created automatically on the first run (`Database:AutoCreate = true` in `appsettings.Development.json`).

### Using a different SQL Server
Edit `ConnectionStrings:DefaultConnection` in `ArticlProject/appsettings.json`, for example
`Server=.\SQLEXPRESS;Database=DBArtical;Trusted_Connection=True;TrustServerCertificate=True`.

## 2. Email confirmation (Gmail SMTP)

Registration requires a confirmed email. Secrets are never stored in the repository.

**Create a Gmail App Password**
1. Turn on 2-Step Verification for the Gmail account (Google Account -> Security).
2. Google Account -> Security -> *App passwords* -> create one (name it "Maqalati").
3. Copy the 16-character password.

**Store it with User Secrets (development)**
Visual Studio: right-click the *ArticlProject* project -> *Manage User Secrets*, then paste:
```json
{
  "Smtp": {
    "SenderEmail": "your-address@gmail.com",
    "Password": "your-16-char-app-password"
  }
}
```
Or from a terminal in the `ArticlProject` folder:
```
dotnet user-secrets set "Smtp:SenderEmail" "your-address@gmail.com"
dotnet user-secrets set "Smtp:Password" "your-16-char-app-password"
```
**Production:** use environment variables `Smtp__SenderEmail` and `Smtp__Password`.

> Until SMTP is configured, the site does not fail: the confirmation email is written to the
> console / Output window (look for "SMTP is not configured") so you can copy the link while testing.

## 3. First administrator

**Development shortcut:** `appsettings.Development.json` has a `Seed` section. On first run in Development the site creates that admin automatically (email confirmed, Admin claim, author profile). Change the values, or delete the section, as you like. Never use this in production.

**Manual way:**

1. Register on the site with the email you want to use and confirm it.
2. Edit the email in `scripts/grant-admin.sql` and run it on the database.
3. Sign out and sign in again. A "الأصناف" and "المستخدمون" menu now appears in the dashboard.

## 4. Roles

| Role | Claim | Can do |
|---|---|---|
| Visitor | none | browse, search, read, publishers directory |
| User | `User` (added at registration) | dashboard, own posts and own profile |
| Admin | `Admin` (SQL insert) | everything, plus all posts, categories, users and site-wide statistics |

**Note on paging:** the cursor-style paging loads the rows and pages them in memory; database-level paging (`Where(...).OrderBy(...).Take(...)` in the repository) is the production upgrade.

## 5. Tests

```
dotnet test
```
The repository tests (Category, Author, AuthorPost) run against an in-memory SQLite database.

## 6. Migrations and production deployment

The auto-create option is a development shortcut. For a real host use migrations:

1. Set `Database:AutoCreate` to `false` (it already is outside Development) and use a **new, empty database**.
2. Create the migrations (Package Manager Console or terminal in the solution folder):
```
dotnet ef migrations add InitialIdentity --context ApplicationDbContext --project ArticlProject --startup-project ArticlProject --output-dir Data/Migrations
dotnet ef migrations add InitialDomain    --context DBContext           --project ArticlProject.Data --startup-project ArticlProject --output-dir Migrations
```
3. Create both schemas:
```
dotnet ef database update --context ApplicationDbContext --project ArticlProject --startup-project ArticlProject
dotnet ef database update --context DBContext --project ArticlProject.Data --startup-project ArticlProject
```
4. Hosts where you can only run SQL - generate idempotent scripts and run them in this order:
```
dotnet ef migrations script --idempotent --context ApplicationDbContext --project ArticlProject --startup-project ArticlProject -o identity.sql
dotnet ef migrations script --idempotent --context DBContext --project ArticlProject.Data --startup-project ArticlProject -o domain.sql
```
(Install the tool once with `dotnet tool install --global dotnet-ef`.)

**Hosting checklist**
- Put the real connection string in `ConnectionStrings__DefaultConnection` (or edit `appsettings.Production.json`, placeholders only).
- Secrets only as environment variables: `Smtp__SenderEmail`, `Smtp__Password`.
- `ASPNETCORE_ENVIRONMENT=Production` (production error page + HSTS), HTTPS enabled on the host.
- `wwwroot/Images` is created at startup if missing; make sure the app can write to it.
- Run `scripts/grant-admin.sql` after the first admin has registered and confirmed the email.

## 7. Project layout

```
ArticlProject            Web: Razor Pages, MVC controllers/views, layouts, Identity pages (Arabic)
ArticlProject.Core       Entities with Data Annotations (Category, Author, AuthorPost)
ArticlProject.Data       IDataHelper<T>, DBContext, repositories (SqlServerEF)
ArticlProject.Tests      MSTest repository tests
```

## 8. Compared with the original course project

Kept the same: solution layout, entity names and fields, `IDataHelper<T>`, repository pattern,
`PostController` / `AuthorController` / `CategoryController`, Razor Pages home / Article / AllUsers / AdminIndex,
claims policies `User` and `Admin`, cursor-style paging, dashboard search, scaffolded Identity pages in Arabic.

Deliberate differences:
- `net8.0` with `Program.cs` instead of .NET Core 3.1 and `Startup.cs`.
- Repositories are `Scoped` and receive the `DBContext` through DI (the original registers singletons that create their own context).
- Connection string comes from configuration (the original hardcodes it); SMTP password comes from secrets (the original hardcodes it).
- Posts and profiles can only be edited / deleted by their owner or an Admin, checked on the server.
- Deleting is always a POST with an anti-forgery token; the old image is removed on replace and delete.
- Uploads: `.jpg .jpeg .png .webp` only, max 2 MB, cleaned file names, folder created if missing.
- Dates are stored in UTC. Lockout after 5 failed logins for 5 minutes. Arabic Identity error messages.
- Author property is spelled `FaceBook` (the original has the typo `Facbook`).
- Admin dashboard numbers are site-wide for Admins, personal for Users.
