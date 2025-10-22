using BlockedCountries.Application.InterFaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Infrastructure.Services
{
    public class BlockedCountryService : IBlockedCountryService
    {
        private readonly IBlockedCountryRepository _repo;
        private readonly IIpGeolocationClient _geo;

        public BlockedCountryService(IBlockedCountryRepository repo, IIpGeolocationClient geo)
        {
            _repo = repo;
            _geo = geo;
        }

        private static string Normalize(string code) => code?.Trim().ToUpperInvariant() ?? "";

        public async Task<bool> AddPermanentAsync(string countryCode, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                throw new ArgumentException("Country code is required.");

            countryCode = Normalize(countryCode);
            return await _repo.AddPermanentAsync(countryCode, ct);
        }

        public async Task<bool> RemovePermanentAsync(string countryCode, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                throw new ArgumentException("Country code is required.");

            countryCode = Normalize(countryCode);
            return await _repo.RemovePermanentAsync(countryCode, ct);
        }

        public async Task<bool> AddTemporalAsync(string countryCode, DateTime expiresAtUtc, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                throw new ArgumentException("Country code is required.");

            countryCode = Normalize(countryCode);
            if (expiresAtUtc <= DateTime.UtcNow)
                throw new ArgumentException("Expiration time must be in the future.");

            return await _repo.AddTemporalAsync(countryCode, expiresAtUtc, ct);
        }

        public async Task<IEnumerable<string>> GetAllBlockedCountriesAsync(CancellationToken ct = default)
        {
            var permanent = await _repo.GetAllPermanentAsync(ct);
            var temporal = await _repo.GetTemporalAsync(ct);

            var temporalActive = temporal
                .Where(t => t.ExpiresAtUtc > DateTime.UtcNow)
                .Select(t => t.CountryCode);

            return permanent
                .Union(temporalActive)
                .Distinct()
                .OrderBy(c => c);
        }

        public async Task<(string? CountryCode, string? CountryName, string? Isp, string Source)> LookupIpAsync(string ip, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(ip))
                throw new ArgumentException("IP is required.");

            return await _geo.LookupAsync(ip, ct);
        }

        public async Task<bool> IsBlockedAsync(string countryCode, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return false;

            countryCode = Normalize(countryCode);
            return await _repo.IsBlockedAsync(countryCode, ct);
        }

        public async Task<bool> IsIpBlockedAsync(string ip, CancellationToken ct = default)
        {
            var lookup = await LookupIpAsync(ip, ct);
            if (lookup.CountryCode == null) return false;

            return await _repo.IsBlockedAsync(lookup.CountryCode, ct);
        }
    }
}
