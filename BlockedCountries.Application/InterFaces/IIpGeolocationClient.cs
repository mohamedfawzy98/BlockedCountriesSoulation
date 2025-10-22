using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Application.InterFaces
{
    public interface IIpGeolocationClient
    {
        Task<(string? CountryCode, string? CountryName, string? Isp, string Source)> LookupAsync(string ip, CancellationToken ct = default);
    }
}
