using BlockedCountries.Application.InterFaces;
using BlockedCountries.Infrastructure.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace BlockedCountries.Tests.Services
{
    public class BlockedCountryServiceTests
    {
        private readonly Mock<IBlockedCountryRepository> _repoMock;
        private readonly Mock<IIpGeolocationClient> _geoMock;
        private readonly BlockedCountryService _service;

        public BlockedCountryServiceTests()
        {
            _repoMock = new Mock<IBlockedCountryRepository>();
            _geoMock = new Mock<IIpGeolocationClient>();
            _service = new BlockedCountryService(_repoMock.Object, _geoMock.Object);
        }

        [Fact(DisplayName = "Should block a new country successfully")]
        public async Task AddPermanentAsync_ShouldAddCountry()
        {
            _repoMock.Setup(x => x.AddPermanentAsync("US", default)).ReturnsAsync(true);

            var result = await _service.AddPermanentAsync("US");

            Assert.True(result);
            _repoMock.Verify(x => x.AddPermanentAsync("US", default), Times.Once);
        }

        [Fact(DisplayName = "Should detect blocked country correctly")]
        public async Task IsBlockedAsync_ShouldReturnTrue_WhenBlocked()
        {
            _repoMock.Setup(x => x.IsBlockedAsync("US", default)).ReturnsAsync(true);
            _geoMock.Setup(x => x.LookupAsync("8.8.8.8", default))
                .ReturnsAsync(("US", "United States", "Google LLC", "ipapi"));

            var result = await _service.IsIpBlockedAsync("8.8.8.8");

            Assert.True(result);
        }

        [Fact(DisplayName = "Should return false for unblocked country")]
        public async Task IsBlockedAsync_ShouldReturnFalse_WhenNotBlocked()
        {
            _repoMock.Setup(x => x.IsBlockedAsync("US", default)).ReturnsAsync(false);
            _geoMock.Setup(x => x.LookupAsync("8.8.8.8", default))
                .ReturnsAsync(("US", "United States", "Google LLC", "ipapi"));

            var result = await _service.IsIpBlockedAsync("8.8.8.8");

            Assert.False(result);
        }

        [Fact(DisplayName = "Should return country info from Lookup")]
        public async Task LookupIpAsync_ShouldReturnCorrectInfo()
        {
            _geoMock.Setup(x => x.LookupAsync("1.1.1.1", default))
                .ReturnsAsync(("AU", "Australia", "Cloudflare", "ipapi"));

            var result = await _service.LookupIpAsync("1.1.1.1");

            Assert.Equal("AU", result.CountryCode);
            Assert.Equal("Australia", result.CountryName);
        }
    }
}
