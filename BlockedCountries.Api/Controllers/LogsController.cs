using BlockedCountries.Application.Dto;
using BlockedCountries.Application.InterFaces;
using BlockedCountries.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace BlockedCountries.Api.Controllers
{
    [ApiController]
    [Route("api/logs")]
    public class LogsController : ControllerBase
    {
        private readonly ILogRepository _repo;

        public LogsController(ILogRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("blocked-attempts")]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {

            var all = await _repo.GetAllAsync();
            var result = all.Select(x => new LogEntry
            {
                Ip = x.Ip,
                Blocked = x.IsBlocked,
                CountryCode = x.CountryCode,
                TimestampUtc = x.TimestampUtc,
                UserAgent = x.UserAgent
            });
            var total = result.Count();
            var paged = result
                .OrderByDescending(l => l.TimestampUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            return Ok(new
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                Data = paged
            });
        }
    }

}
