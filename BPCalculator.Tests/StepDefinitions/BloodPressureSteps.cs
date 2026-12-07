using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Reqnroll;

namespace BPCalculator.Tests.StepDefinitions
{
    [Binding]
    public class BloodPressureSteps
    {
        private readonly BloodPressure _bp = new BloodPressure();
        private BPCategory _category;
        private bool _isValid;

        [Given("my systolic pressure is {int}")]
        public void GivenMySystolicPressureIs(int systolic)
        {
            _bp.Systolic = systolic;
        }

        [Given("my diastolic pressure is {int}")]
        public void GivenMyDiastolicPressureIs(int diastolic)
        {
            _bp.Diastolic = diastolic;
        }

        [When("I calculate my blood pressure category")]
        public void WhenICalculateMyBloodPressureCategory()
        {
            _category = _bp.Category;
        }

        [Then("the category should be {string}")]
        public void ThenTheCategoryShouldBe(string expected)
        {
            Assert.Equal(expected, DisplayName(_category));
        }

        [When("I validate my reading")]
        public void WhenIValidateMyReading()
        {
            var results = new List<ValidationResult>();
            _isValid = Validator.TryValidateObject(
                _bp, new ValidationContext(_bp), results, validateAllProperties: true);
        }

        [Then("the reading should be {word}")]
        public void ThenTheReadingShouldBe(string outcome)
        {
            Assert.Equal(outcome == "accepted", _isValid);
        }

        [Then("the advice should mention {string}")]
        public void ThenTheAdviceShouldMention(string expected)
        {
            Assert.Contains(expected, _bp.Advice);
        }

        // Reads the text from the [Display(Name = ...)] attribute on the enum value
        private static string DisplayName(BPCategory category)
        {
            return typeof(BPCategory)
                .GetField(category.ToString())!
                .GetCustomAttribute<DisplayAttribute>()!
                .Name!;
        }
    }
}