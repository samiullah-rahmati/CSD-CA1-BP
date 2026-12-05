using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BPCalculator.Tests
{
    public class PageIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public PageIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task HomePage_ShowsCalculatorAndDefaultCategory()
        {
            var response = await _client.GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var html = await response.Content.ReadAsStringAsync();
            Assert.Contains("BP Category Calculator", html);
            Assert.Contains("Ideal Blood Pressure", html);   // default 100/60
        }

        [Theory]
        [InlineData("/Privacy")]
        [InlineData("/Error")]
        public async Task OtherPages_ReturnSuccess(string url)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}