using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BPCalculator.Tests
{
    public class CategoryAdviceTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public CategoryAdviceTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData(85, 55, "see a doctor if you feel dizzy or unwell")]
        [InlineData(100, 60, "ideal range")]
        [InlineData(125, 75, "Re-check it regularly")]
        [InlineData(150, 95, "consult a doctor")]
        public void Advice_MatchesCategory(int systolic, int diastolic, string expectedText)
        {
            var bp = new BloodPressure { Systolic = systolic, Diastolic = diastolic };

            Assert.Contains(expectedText, bp.Advice);
        }

        [Fact]
        public async Task HomePage_ShowsAdviceForDefaultReading()
        {
            var response = await _client.GetAsync("/");

            response.EnsureSuccessStatusCode();
            var html = await response.Content.ReadAsStringAsync();
            Assert.Contains("Keep up your healthy habits", html);
        }
    }
}
