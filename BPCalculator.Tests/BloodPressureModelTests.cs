using BPCalculator.Pages;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Xunit;

namespace BPCalculator.Tests
{
    public class BloodPressureModelTests
    {
        [Fact]
        public void OnGet_SetsDefaultReading()
        {
            var model = new BloodPressureModel();

            model.OnGet();

            Assert.Equal(100, model.BP.Systolic);
            Assert.Equal(60, model.BP.Diastolic);
        }

        [Theory]
        [InlineData(120, 80, true)]    // systolic greater: accepted
        [InlineData(100, 99, true)]
        [InlineData(80, 80, false)]    // equal: rejected
        [InlineData(70, 90, false)]    // systolic lower: rejected
        public void OnPost_RequiresSystolicGreaterThanDiastolic(int systolic, int diastolic, bool expectedValid)
        {
            var model = new BloodPressureModel
            {
                BP = new BloodPressure { Systolic = systolic, Diastolic = diastolic }
            };

            var result = model.OnPost();

            Assert.IsType<PageResult>(result);
            Assert.Equal(expectedValid, model.ModelState.IsValid);
        }
    }
}