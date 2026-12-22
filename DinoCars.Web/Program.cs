using DinoCars.AppLogic;
using DinoCars.AppLogic.Availability;
using DinoCars.AppLogic.Notifications;
using DinoCars.AppLogic.Quotes;
using DinoCars.AppLogic.Reservations;
using DinoCars.Infrastructure;
using DinoCars.Infrastructure.Data;
using DinoCars.Infrastructure.Identity;
using DinoCars.Infrastructure.Media;
using DinoCars.Web.Components;
using DinoCars.Web.Components.Account;
using DinoCars.Web.Endpoints;
using DinoCars.Web.Errors;
using DinoCars.Web.Helpers;
using DinoCars.Web.Hosting;
using DinoCars.Web.Localization;
using DinoCars.Web.Reviews;
using DinoCars.Web.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Don't announce the web server software in every response.
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Public site in Dutch (default), English (/en), French (/fr), Turkish (/tr) and Arabic (/ar). See Localization/.
builder.Services.AddSiteLanguages();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Cookie rules (HTTPS only, one cookie for every language path): see CookieExtensions.
builder.Services.AddSecureCookies();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.Configure<WorkshopOptions>(builder.Configuration.GetSection(WorkshopOptions.SectionName));
builder.Services.Configure<BookingProtectionOptions>(builder.Configuration.GetSection(BookingProtectionOptions.SectionName));
builder.Services.Configure<QuoteProtectionOptions>(builder.Configuration.GetSection(QuoteProtectionOptions.SectionName));
builder.Services.Configure<NotificationOptions>(builder.Configuration.GetSection(NotificationOptions.SectionName));
builder.Services.Configure<GarageContactOptions>(garage =>
{
    garage.Name = GarageInfo.Name;
    garage.Phone = GarageInfo.Phone;
    garage.Address = GarageInfo.Address;
    garage.MapsLink = GarageInfo.MapsLink;
});
builder.Services.Configure<CanonicalHostOptions>(builder.Configuration.GetSection(CanonicalHostOptions.SectionName));
builder.Services.AddAppLogic();
builder.Services.AddSingleton<ReviewAvatarLinks>();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;

    // Identity schema with the passkeys table (AspNetUserPasskeys), needed for Face ID / fingerprint login.
    // Without this line EF Core treats that table as unused and a migration drops it.
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;

    // Keep the key columns of AspNetUserLogins/AspNetUserTokens at the length the database already has
    // (450). Schema version 3 would otherwise default to 128, and SQL Server can't shrink a primary-key column.
    options.Stores.MaxLengthForKeys = 450;

    // Brute-force protection: 5 wrong passwords = locked for 15 minutes
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

    // Staff accounts protect customer data, so require a long password
    options.Password.RequiredLength = 12;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<DutchIdentityErrorDescriber>();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

// Behind Azure App Service the app sits behind a reverse proxy. These headers tell the app
// the visitor's real IP address and that the original request was HTTPS.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Rate limiting per visitor: one limit for the whole site, a strict one for sign-in attempts.
builder.Services.AddSiteRateLimiting();

// HTTPS only, remembered by browsers for a year (sent outside Development).
builder.Services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));

// /health tells Azure the app is up (App Service health check), so a broken instance gets restarted.
builder.Services.AddHealthChecks();

var app = builder.Build();

// In production the database is updated on start-up (see appsettings.Production.json);
// locally you keep using Update-Database, so you stay in control of your own database.
if (app.Configuration.GetValue<bool>(DatabaseMigrationExtensions.ApplyOnStartupSetting))
    await app.Services.ApplyDatabaseMigrationsAsync();

await IdentitySeeder.SeedAsync(app.Services, app.Configuration);

// Configure the HTTP request pipeline.
app.UseForwardedHeaders();
app.UseSecurityHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// dinocarsalken.be → https://www.dinocarsalken.be (Site:CanonicalHost); after HSTS so the redirect carries it too.
app.UseCanonicalHost();

// "/en/afspraak" → page "/afspraak" in English. Before routing, so the pages match without the prefix.
app.UseSiteLanguages();

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseErrorPagesAsPageViews();
app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseMediaFiles();

// Explicit, so routing (and sign-in checks) run after the language prefix is removed.
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

// SEO: robots.txt and sitemap.xml (see Endpoints/SeoEndpoints.cs).
app.MapSeoEndpoints();

// Google reviewers' profile photos, served by this site (see Endpoints/ReviewAvatarEndpoints.cs).
app.MapReviewAvatarEndpoints();

// "/review": forwards to Google's "write a review" window (e-mails and the printed QR card).
app.MapReviewLinkEndpoints();

app.MapHealthChecks("/health");

app.Run();


