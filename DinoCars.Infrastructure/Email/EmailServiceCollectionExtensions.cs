using DinoCars.AppLogic.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DinoCars.Infrastructure.Email
{
    internal static class EmailServiceCollectionExtensions
    {
        private static readonly Uri BrevoApiBase = new("https://api.brevo.com/v3/");

        public static IServiceCollection AddEmail(this IServiceCollection services, IConfiguration configuration)
        {
            var section = configuration.GetSection(EmailOptions.SectionName);
            services.Configure<EmailOptions>(section);

            services.AddSingleton<ChannelEmailOutbox>();
            services.AddSingleton<IEmailOutbox>(provider => provider.GetRequiredService<ChannelEmailOutbox>());
            services.AddHostedService<EmailDispatchService>();

            if (section.Get<EmailOptions>()?.IsBrevoConfigured == true)
            {
                services.AddHttpClient(BrevoEmailTransport.HttpClientName, client =>
                {
                    client.BaseAddress = BrevoApiBase;
                    client.Timeout = TimeSpan.FromSeconds(15);
                });
                services.AddSingleton<IEmailTransport, BrevoEmailTransport>();
            }
            else
            {
                services.AddSingleton<IEmailTransport, LoggingEmailTransport>();
            }

            return services;
        }
    }
}
