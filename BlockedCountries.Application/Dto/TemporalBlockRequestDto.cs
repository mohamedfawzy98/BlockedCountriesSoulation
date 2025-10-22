using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Application.Dto
{
    public class TemporalBlockRequestDto
    {
        public string CountryCode { get; set; } = "";
        public int DurationMinutes { get; set; }
    }
}
