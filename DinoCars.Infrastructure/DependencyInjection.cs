using DinoCars.AppLogic;
using DinoCars.AppLogic.Listings;
using DinoCars.AppLogic.Quotes;
using DinoCars.Infrastructure.Data;
using DinoCars.Infrastructure.Email;
using DinoCars.Infrastructure.GoogleReviews;
using DinoCars.Infrastructure.Media;
using DinoCars.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DinoCars.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<ApplicationDbContext>(options => options
                // Azure SQL can drop a connection for a moment (maintenance, failover);
                // EF Core then retries the query instead of showing the visitor an error.
                .UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null))
                .UseSeeding((context, _) => DbSeeder.Seed(context))
                .UseAsyncSeeding((context, _, cancellationToken) => DbSeeder.SeedAsync(context, cancellationToken)));
            services.AddSingleton<IClock, SystemClock>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IServiceTypeRepository, ServiceTypeRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IReservationRepository, ReservationRepository>();

            // Car listings (occasies) and their photos.
            services.AddScoped<IListingRepository, ListingRepository>();
            services.Configure<MediaOptions>(configuration.GetSection(MediaOptions.SectionName));
            services.AddSingleton<IImageStorage, LocalImageStorage>();
            services.AddSingleton<IImageProcessor, ImageSharpImageProcessor>();

            // Quote requests (offertes).
            services.AddScoped<IQuoteRequestRepository, QuoteRequestRepository>();

            // E-mail: queued by the app, sent in the background (Brevo, or only logged when not configured).
            services.AddEmail(configuration);

            // Google reviews on the home page (Places API), and the reviewers' photos served through this site.
            services.AddGoogleReviews(configuration);

            // GDPR: daily clean-up of customer data older than the retention period.
            services.Configure<DataRetentionOptions>(configuration.GetSection(DataRetentionOptions.SectionName));
            services.AddHostedService<DataRetentionService>();

            return services;
        }
    }
}
