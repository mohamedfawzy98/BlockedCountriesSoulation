using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Application.InterFaces
{
    public interface IBlockedCountryService
    {
        Task<IEnumerable<string>> GetAllBlockedCountriesAsync(CancellationToken ct = default);
        Task<bool> AddPermanentAsync(string countryCode, CancellationToken ct = default);
        Task<bool> RemovePermanentAsync(string countryCode, CancellationToken ct = default);
        Task<bool> IsBlockedAsync(string countryCode, CancellationToken ct = default);
        Task<bool> AddTemporalAsync(string countryCode, DateTime expiresAtUtc, CancellationToken ct = default);

        Task<(string? CountryCode, string? CountryName, string? Isp, string Source)> LookupIpAsync(string ip, CancellationToken ct = default);
        Task<bool> IsIpBlockedAsync(string ip, CancellationToken ct = default);

    }

}
