using BlockedCountries.Application.Dto;
using BlockedCountries.Application.InterFaces;
using BlockedCountries.Domain.Model;
using BlockedCountries.Domain.ValueObjects;
using BlockedCountries.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BlockedCountries.Api.Controllers
{
    [ApiController]
    [Route("api/ip")]
    public class IpController : ControllerBase
    {
        private readonly IIpGeolocationClient _geoClient;
        private readonly IBlockedCountryService _blockedCountry;
        private readonly IBlockedCountryRepository _blockedRepo;
        private readonly ILogRepository _logRepo;

        public IpController(
            IIpGeolocationClient geoClient,
            IBlockedCountryRepository blockedRepo,
            ILogRepository logRepo ,
            IBlockedCountryService blockedCountry)
        {
            _geoClient = geoClient;
            _blockedRepo = blockedRepo;
            _logRepo = logRepo;
            _blockedCountry = blockedCountry;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] string? ipAddress, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                if (string.IsNullOrEmpty(ipAddress))
                    return BadRequest("Unable to determine your IP address");
            }

            if (!IPAddress.TryParse(ipAddress, out _))
                return BadRequest("Invalid IP format");

            var result = await _geoClient.LookupAsync(ipAddress, ct);

            if (result.CountryCode == null)
                return NotFound("Unable to fetch IP info from remote service");

            return Ok(new
            {
                Ip = ipAddress,
                CountryCode = result.CountryCode,
                CountryName = result.CountryName,
                Isp = result.Isp,
                Source = result.Source
            });
        }


        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "::1";
            var userAgent = Request.Headers["User-Agent"].ToString();

            var lookup = await _blockedCountry.LookupIpAsync(ip);
            var isBlocked = await _blockedRepo.IsBlockedAsync(lookup.CountryCode ?? "");

            await _logRepo.LogAsync(new logEntryDto
            {
                Ip = ip,
                CountryCode = lookup.CountryCode,
                IsBlocked = isBlocked,
                UserAgent = userAgent,
                TimestampUtc = DateTime.UtcNow
            });

            if (isBlocked)
                return Forbid($"Access denied for {lookup.CountryCode}");

            return Ok(new
            {
                ip,
                lookup.CountryCode,
                lookup.CountryName,
                lookup.Isp,
                isBlocked
            });
        }


    }
}
