using ArticlProject.Code;
using ArticlProject.Core;
using ArticlProject.Data;
using ArticlProject.Data.SqlServerEF;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Two separate contexts share one database: Identity tables and the article (domain) tables.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDbContext<DBContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;          // real email confirmation
        options.Lockout.AllowedForNewUsers = true;              // brute-force protection
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddErrorDescriber<ArabicIdentityErrorDescriber>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Claims-based policies: every registered user gets the "User" claim; admins get "Admin".
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("User", policy => policy.RequireClaim("User", "User"));
    options.AddPolicy("Admin", policy => policy.RequireClaim("Admin", "Admin"));
});

// SMTP settings come from configuration (User Secrets in development, environment variables in production).
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddTransient<IEmailSender, EmailSender>();

// Repositories (scoped: one DbContext per request).
builder.Services.AddScoped<IDataHelper<Category>, CategoryEntity>();
builder.Services.AddScoped<IDataHelper<Author>, AuthorEntity>();
builder.Services.AddScoped<IDataHelper<AuthorPost>, AuthorPostEntity>();
builder.Services.AddScoped<FilesHelper>();

// MVC controllers and Razor Pages (including the Identity pages) live side by side.
builder.Services.AddControllersWithViews(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Make sure the upload folder exists (also created by FilesHelper if missing on the host).
Directory.CreateDirectory(Path.Combine(app.Environment.WebRootPath ?? Path.Combine(app.Environment.ContentRootPath, "wwwroot"), "Images"));

// Optional development convenience: create the tables on first run (see README).
DatabaseInitializer.Initialize(app.Services, app.Configuration, app.Logger);

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
