using BPCalculator.Pages;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace BPCalculator.Tests
{
    public class PostHandlerRobustnessTests
    {
        [Fact]
        public void OnPost_WithoutReading_ReturnsBadRequestInsteadOfCrashing()
        {
            var model = new BloodPressureModel();   // BP stays null, like a malformed POST
            var result = model.OnPost();
            Assert.IsType<BadRequestResult>(result);
        }
    }
}
