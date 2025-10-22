using BlockedCountries.Application.InterFaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BlockedCountries.Infrastructure.Background
{
    public class TemporalCleanupService : BackgroundService
    {
        private readonly IBlockedCountryRepository _repo;
        private readonly ILogger<TemporalCleanupService> _logger;

        public TemporalCleanupService(IBlockedCountryRepository repo, ILogger<TemporalCleanupService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Temporal cleanup service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var removedCount = await (_repo as dynamic).CleanupExpiredAsync(stoppingToken);
                    if (removedCount > 0)
                        _logger.LogInformation($"Cleanup: removed {removedCount} expired temporal blocks.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error cleaning up temporal blocks.");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}
