using BlockedCountries.Application.Dto;
using BlockedCountries.Application.InterFaces;
using Microsoft.AspNetCore.Mvc;

namespace BlockedCountries.Api.Controllers
{

    [ApiController]
    [Route("api/countries")]
    public class CountriesController : ControllerBase
    {
        private readonly IBlockedCountryService _service;

        public CountriesController(IBlockedCountryService service)
        {
            _service = service;
        }

        [HttpGet("blocked")]
        public async Task<IActionResult> GetBlocked([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            var result = await _service.GetAllBlockedCountriesAsync();

            if (!string.IsNullOrWhiteSpace(search))
                result = result.Where(c => c.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase));

            var total = result.Count();
            var paged = result.Skip((page - 1) * pageSize).Take(pageSize);

            return Ok(new
            {
                Total = total,
                Page = page,
                PageSize = pageSize,
                Data = paged
            });
        }

        [HttpPost("block")]
        public async Task<IActionResult> AddBlocked([FromBody] string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return BadRequest("Country code is required");

            var added = await _service.AddPermanentAsync(countryCode);
            if (!added)
                return Conflict("Already blocked");
            
            return Ok($"Country {countryCode.ToUpperInvariant()} permanently blocked");
        }

        [HttpPost("temporal-block")]
        public async Task<IActionResult> AddTemporalBlock([FromBody] TemporalBlockRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.CountryCode))
                return BadRequest("Country code is required");

            var code = request.CountryCode.Trim().ToUpperInvariant();
            if (code.Length != 2)
                return BadRequest("Invalid country code Must be ISO Alpha-2");

            if (request.DurationMinutes < 1 || request.DurationMinutes > 1440)
                return BadRequest("Duration must be between 1 and 1440 minutes");

            var existing = await _service.IsBlockedAsync(code);
            if (existing)
                return Conflict($"Country {code} is already blocked");

            var expires = DateTime.UtcNow.AddMinutes(request.DurationMinutes);
            var added = await _service.AddTemporalAsync(code, expires);

            if (!added)
                return Conflict($"Country {code} is already temporarily blocked");

            return Ok(new
            {
                Message = $"Country {code} blocked for {request.DurationMinutes} minutes",
                ExpiresAtUtc = expires
            });
        }

      

        [HttpDelete("block/{countryCode}")]
        public async Task<IActionResult> DeleteBlocked(string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return BadRequest("Country code is required");

            var removed = await _service.RemovePermanentAsync(countryCode);
            if (!removed)
                return NotFound("Country not found in blocked list");

            return Ok($"Country {countryCode.ToUpperInvariant()} unblocked successfully");
        }
    }
}
