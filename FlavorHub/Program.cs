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
    .AddEntityFrameworkStores < ApplicationDbContext>();

// Tokens (JWT) for programs. The cookie stays for browsers: this adds a SECOND way in.
string? jwt_key = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwt_key))
{
    throw new Exception("Put a Jwt:Key in appsettings.json");
}
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        // Keep the claim names as written in the token, so "role" stays "role"
        options.MapInboundClaims = false;

        TokenValidationParameters rules = new TokenValidationParameters();
        rules.ValidateIssuer = true;                // made by FlavorHub?
        rules.ValidIssuer = builder.Configuration["Jwt:Issuer"];
        rules.ValidateAudience = true;              // made for FlavorHub's API?
        rules.ValidAudience = builder.Configuration["Jwt:Audience"];
        rules.ValidateLifetime = true;              // not expired?
        rules.ValidateIssuerSigningKey = true;      // signed with OUR key?
        rules.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt_key));
        rules.RoleClaimType = "role";               // the roles are in the "role" claim
        rules.ClockSkew = TimeSpan.Zero;
        options.TokenValidationParameters = rules;
    });

// A policy: a named rule. "CanDeleteReview" = Moderator or Admin.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanDeleteReview", policy => policy.RequireRole("Moderator", "Admin"));

    // Locked unless you say otherwise: a page with no [AllowAnonymous] needs a signed-in user.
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

// Start-up seed: the roles and the test accounts. A scope, because there is no request yet.
using (IServiceScope scope = app.Services.CreateScope())
{
    await IdentitySeeder.Run(scope.ServiceProvider, app.Configuration);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// After UseStaticFiles (CSS and images aren't logged), before UseRouting.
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
