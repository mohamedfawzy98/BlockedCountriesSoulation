using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Domain.Model
{
    public class LogEntry
    {
        public string Ip { get; init; } = null!;
        public DateTime TimestampUtc { get; init; } = DateTime.UtcNow;
        public string? CountryCode { get; init; }
        public bool Blocked { get; init; }
        public string? UserAgent { get; init; }
    }
}
