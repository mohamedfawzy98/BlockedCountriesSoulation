using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Domain.ValueObjects
{
    public record IpLookupResult(
    string Ip,
    string? CountryCode,
    string? CountryName,
    string? Isp,
    bool IsBlocked,
    string Source,
    DateTime? CachedUntilUtc);
}
