using System.Text;
using FlavorHub.Middleware;
using FlavorHub.Data;
using FlavorHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseLazyLoadingProxies().UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddSingleton<IRatingCalculator, RatingCalculator>();
builder.Services.AddScoped<RecipeQueries>();

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<FlavorHub.Filters.LogActionFilter>();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Tokens (JWT) for programs. The cookie stays for browsers: this adds a SECOND way in.
string? jwt_key = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwt_key))
{
    throw new Exception("Put a Jwt:Key in appsettings.json");
}
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        TokenValidationParameters rules = new TokenValidationParameters();
        rules.ValidateIssuer = true;
        rules.ValidIssuer = builder.Configuration["Jwt:Issuer"];
        rules.ValidateAudience = true;
        rules.ValidAudience = builder.Configuration["Jwt:Audience"];
        rules.ValidateLifetime = true;
        rules.ValidateIssuerSigningKey = true;
        rules.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt_key));
        rules.RoleClaimType = "role";
        rules.ClockSkew = TimeSpan.Zero;
        options.TokenValidationParameters = rules;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanDeleteReview", policy => policy.RequireRole("Moderator", "Admin"));
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

var app = builder.Build();

// Start-up seed and migration execution block
using (IServiceScope scope = app.Services.CreateScope())
{
    ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();

    await IdentitySeeder.Run(scope.ServiceProvider, app.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

public partial class Program { }
