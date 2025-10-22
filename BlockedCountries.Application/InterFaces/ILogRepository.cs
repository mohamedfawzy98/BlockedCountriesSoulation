using BlockedCountries.Application.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Application.InterFaces
{
    public interface ILogRepository
    {
        Task LogAsync(logEntryDto entry, CancellationToken ct = default);

        Task<IEnumerable<logEntryDto>> GetAllAsync(CancellationToken ct = default);
    }
}
