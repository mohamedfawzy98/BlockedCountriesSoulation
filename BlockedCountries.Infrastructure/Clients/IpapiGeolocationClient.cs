using BlockedCountries.Application.InterFaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using BlockedCountries.Application.Dto;

namespace BlockedCountries.Infrastructure.Clients
{
    public class IpapiGeolocationClient : IIpGeolocationClient
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;
        private readonly string? _apiKey;

        public IpapiGeolocationClient(HttpClient http, IConfiguration config)
        {
            _http = http;
            _baseUrl = config["ipgeolocation:BaseUrl"] ?? "https://api.ipgeolocation.io/ipgeo";
            _apiKey = config["ipgeolocation:ApiKey"];
        }

        public async Task<(string? CountryCode, string? CountryName, string? Isp, string Source)> LookupAsync(
            string ip,
            CancellationToken ct = default)
        {
            try
            {
                if (ip == "::1" || ip == "127.0.0.1")
                    return ("LOCAL", "Localhost", "N/A", "internal");

                var url = $"{_baseUrl}?apiKey={_apiKey}&ip={ip}";


                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(TimeSpan.FromSeconds(20));
                using var resp = await _http.GetAsync(url, cts.Token);

                if (!resp.IsSuccessStatusCode)
                    return (null, null, null, $"remote_error_{resp.StatusCode}");

                var json = await resp.Content.ReadFromJsonAsync<IpapiResponseDto>(cancellationToken: ct);

                if (json == null)
                    return (null, null, null, "remote_empty");

                return (
                    json.country_code2?.ToUpperInvariant(),
                    json.country_name,
                    json.organization,
                    "ipgeolocation.io"
                );
            }
            catch (Exception ex)
            {
                return (null, null, null, $"error_{ex.Message}");
            }
        }

    }
}

