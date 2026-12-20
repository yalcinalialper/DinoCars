using DinoCars.AppLogic;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DinoCars.Infrastructure.GoogleReviews
{
    /// <summary>
    /// Caps the paid Google requests per (UTC) day, so a busy day or a crawler can't run up a bill.
    /// In memory: a restart resets the count, so also set a quota in Google Cloud as the hard limit.
    /// </summary>
    internal sealed class DailyRequestBudget(IClock clock, IOptions<GooglePlacesOptions> options, ILogger<DailyRequestBudget> logger)
    {
        private readonly Lock _lock = new();
        private DateOnly _day;
        private int _used;

        /// <summary>Takes one request from today's budget; false when it's used up.</summary>
        public bool TryConsume()
        {
            var today = DateOnly.FromDateTime(clock.UtcNow);
            var limit = Math.Max(0, options.Value.MaxRequestsPerDay);

            lock (_lock)
            {
                if (today != _day)
                {
                    _day = today;
                    _used = 0;
                }

                if (_used < limit)
                {
                    _used++;
                    return true;
                }

                if (_used == limit)
                {
                    _used++; // log only once a day
                    logger.LogInformation(
                        "Daily budget of {Limit} Google Places requests reached; the reviews section shows only links until midnight UTC.",
                        limit);
                }

                return false;
            }
        }
    }
}
