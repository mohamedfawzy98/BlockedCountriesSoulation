using BlockedCountries.Application.InterFaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Infrastructure.Repositories
{
    public class InMemoryBlockedCountryRepository : IBlockedCountryRepository
    {
        private readonly ConcurrentDictionary<string, DateTime?> _permanent = new();
        private readonly ConcurrentDictionary<string, DateTime> _temporal = new();

        private static string Normalize(string code) => code?.Trim().ToUpperInvariant() ?? "";

        public Task<bool> AddPermanentAsync(string countryCode, CancellationToken ct = default)
        {
            countryCode = Normalize(countryCode);
            return Task.FromResult(_permanent.TryAdd(countryCode, null));
        }

        public Task<bool> RemovePermanentAsync(string countryCode, CancellationToken ct = default)
        {
            countryCode = Normalize(countryCode);
            return Task.FromResult(_permanent.TryRemove(countryCode, out _));
        }

        public Task<IEnumerable<string>> GetAllPermanentAsync(CancellationToken ct = default)
        {
            return Task.FromResult(_permanent.Keys.AsEnumerable());
        }

        public Task<bool> AddTemporalAsync(string countryCode, DateTime expiresAtUtc, CancellationToken ct = default)
        {
            countryCode = Normalize(countryCode);
            return Task.FromResult(_temporal.TryAdd(countryCode, expiresAtUtc));
        }

        public Task<bool> RemoveTemporalAsync(string countryCode, CancellationToken ct = default)
        {
            countryCode = Normalize(countryCode);
            return Task.FromResult(_temporal.TryRemove(countryCode, out _));
        }

        public Task<IEnumerable<(string CountryCode, DateTime ExpiresAtUtc)>> GetTemporalAsync(CancellationToken ct = default)
        {
            var result = _temporal.Select(x => (x.Key, x.Value));
            return Task.FromResult(result);
        }

        public Task<bool> IsBlockedAsync(string countryCode, CancellationToken ct = default)
        {
            countryCode = Normalize(countryCode);

            if (_permanent.ContainsKey(countryCode))
                return Task.FromResult(true);

            if (_temporal.TryGetValue(countryCode, out var expires))
            {
                if (expires > DateTime.UtcNow)
                    return Task.FromResult(true);

                _temporal.TryRemove(countryCode, out _);
            }

            return Task.FromResult(false);
        }

        

        public Task<int> CleanupExpiredAsync(CancellationToken ct = default)
        {
            int removed = 0;
            foreach (var kv in _temporal)
            {
                if (kv.Value <= DateTime.UtcNow)
                {
                    _temporal.TryRemove(kv.Key, out _);
                    removed++;
                }
            }
            return Task.FromResult(removed);
        }
    }
}
