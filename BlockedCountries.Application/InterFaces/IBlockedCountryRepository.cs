using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Application.InterFaces
{
    public interface IBlockedCountryRepository
    {
        Task<bool> AddPermanentAsync(string countryCode, CancellationToken ct = default);
        Task<bool> RemovePermanentAsync(string countryCode, CancellationToken ct = default);
        Task<bool> AddTemporalAsync(string countryCode, DateTime expiresAtUtc, CancellationToken ct = default);
        Task<bool> RemoveTemporalAsync(string countryCode, CancellationToken ct = default);
        Task<bool> IsBlockedAsync(string countryCode, CancellationToken ct = default);
        Task<IEnumerable<string>> GetAllPermanentAsync(CancellationToken ct = default);
        Task<IEnumerable<(string CountryCode, DateTime ExpiresAtUtc)>> GetTemporalAsync(CancellationToken ct = default);


    }
}
