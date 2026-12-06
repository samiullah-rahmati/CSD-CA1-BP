using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace BPCalculator.E2ETests
{
    public class CalculatorE2ETests : PageTest
    {
        // The environment to test comes from the pipeline (or from you, locally)
        private static readonly string BaseUrl =
            Environment.GetEnvironmentVariable("BASE_URL")
            ?? throw new InvalidOperationException("Set the BASE_URL environment variable to the site to test.");

        private async Task EnterReading(string systolic, string diastolic)
        {
            await Page.GotoAsync(BaseUrl);
            await Page.FillAsync("#BP_Systolic", systolic);
            await Page.FillAsync("#BP_Diastolic", diastolic);
            await Page.ClickAsync("input[type=submit], button[type=submit]");
        }

        [Fact]
        public async Task HomePage_LoadsWithDefaultReading()
        {
            await Page.GotoAsync(BaseUrl);

            await Expect(Page.Locator("body")).ToContainTextAsync("BP Category Calculator");
            await Expect(Page.Locator("body")).ToContainTextAsync("Ideal Blood Pressure");
        }

        [Theory]
        [InlineData("85", "55", "Low Blood Pressure")]
        [InlineData("100", "60", "Ideal Blood Pressure")]
        [InlineData("120", "70", "Pre-High Blood Pressure")]
        [InlineData("150", "85", "High Blood Pressure")]
        public async Task SubmittingAReading_ShowsTheExpectedCategory(string systolic, string diastolic, string expected)
        {
            await EnterReading(systolic, diastolic);

            await Expect(Page.Locator("body")).ToContainTextAsync(expected);
        }

        [Fact]
        public async Task OutOfRangeSystolic_ShowsValidationMessage()
        {
            await EnterReading("300", "80");

            await Expect(Page.Locator("body")).ToContainTextAsync("Invalid Systolic Value");
        }

        [Fact]
        public async Task SystolicNotGreaterThanDiastolic_ShowsValidationMessage()
        {
            await EnterReading("80", "90");

            await Expect(Page.Locator("body")).ToContainTextAsync("Systolic must be greater than Diastolic");
        }
    }
}