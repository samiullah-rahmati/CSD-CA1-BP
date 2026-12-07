using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BPCalculator.Tests
{
    public class SecurityHeadersTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public SecurityHeadersTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/Privacy")]
        [InlineData("/css/site.css")]
        public async Task Responses_CarrySecurityHeaders(string url)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal("nosniff", GetHeader(response, "X-Content-Type-Options"));
            Assert.Equal("DENY", GetHeader(response, "X-Frame-Options"));
            Assert.Equal("same-origin", GetHeader(response, "Cross-Origin-Resource-Policy"));
            Assert.Contains("frame-ancestors 'none'", GetHeader(response, "Content-Security-Policy"));
        }

        [Fact]
        public async Task HomePage_OverHttps_AntiforgeryCookieIsSecureAndHttpOnly()
        {
            var httpsClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost")
            });

            var response = await httpsClient.GetAsync("/");

            var cookie = response.Headers.GetValues("Set-Cookie")
                .Single(c => c.StartsWith(".AspNetCore.Antiforgery", StringComparison.Ordinal));
            Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        }

        private static string GetHeader(HttpResponseMessage response, string name)
        {
            Assert.True(response.Headers.TryGetValues(name, out var values), $"Missing header: {name}");
            return values.Single();
        }
    }
}
