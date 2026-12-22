using DinoCars.AppLogic.Reviews;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DinoCars.Infrastructure.GoogleReviews
{
    internal static class GoogleReviewsServiceCollectionExtensions
    {
        private static readonly Uri PlacesApiBase = new("https://places.googleapis.com/v1/");

        public static IServiceCollection AddGoogleReviews(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<GooglePlacesOptions>(configuration.GetSection(GooglePlacesOptions.SectionName));
            services.AddSingleton<DailyRequestBudget>();
            services.AddSingleton<IGoogleReviewLink, GoogleReviewLink>();

            services.AddHttpClient(GooglePlacesReviewsSource.HttpClientName, client =>
            {
                client.BaseAddress = PlacesApiBase;
                client.Timeout = TimeSpan.FromSeconds(5); // the section streams in, but don't keep it waiting
                client.MaxResponseContentBufferSize = 1024 * 1024;
            });
            services.AddSingleton<IGoogleReviewsSource, GooglePlacesReviewsSource>();

            services.AddHttpClient(GoogleAvatarSource.HttpClientName, client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    client.MaxResponseContentBufferSize = GoogleAvatarSource.MaxBytes;
                })
                // A redirect could lead away from Google's photo servers: don't follow it.
                .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });
            services.AddSingleton<IGoogleAvatarSource, GoogleAvatarSource>();

            return services;
        }
    }
}
