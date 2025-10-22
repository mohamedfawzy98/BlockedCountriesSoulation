using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Application.Dto
{
    public class logEntryDto
    {
        public string IpAddress { get; init; } = null!;
        public string Ip { get; init; } = null!;
        public DateTime CheckedAtUtc { get; init; } = DateTime.UtcNow;
        public DateTime TimestampUtc { get; init; } = DateTime.UtcNow;
        public string? CountryCode { get; init; }
        public bool IsBlocked { get; init; }
        public string? UserAgent { get; init; }
        public string? CountryName { get; init; }
        public string? Isp { get; init; }
    }
}
