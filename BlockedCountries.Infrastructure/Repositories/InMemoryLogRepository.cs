using BlockedCountries.Application.Dto;
using BlockedCountries.Application.InterFaces;
using BlockedCountries.Domain.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockedCountries.Infrastructure.Repositories
{
    public class InMemoryLogRepository : ILogRepository
    {
        private readonly ConcurrentBag<logEntryDto> _logs = new();

        public Task LogAsync(logEntryDto entry, CancellationToken ct = default)
        {
            _logs.Add(entry);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<logEntryDto>> GetAllAsync(CancellationToken ct = default)
        {
            return Task.FromResult(_logs.AsEnumerable());
        }

    }

}
