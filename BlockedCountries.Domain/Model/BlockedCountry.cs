using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Domain.Model
{
    public class BlockedCountry
    {
        public string CountryCode { get; init; } = null!;
        public bool IsPermanent { get; init; } = true;
        public DateTime? ExpiresAtUtc { get; init; }
    }
}
