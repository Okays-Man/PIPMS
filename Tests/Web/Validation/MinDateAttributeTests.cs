using Web.ViewModels.Validation;
using System.ComponentModel.DataAnnotations;

namespace Tests.Web.Validation
{
    public class MinDateAttributeTests
    {
        private class TestModel
        {
            [MinDate("2000-01-01")]
            public DateOnly StartDate { get; set; }
        }

        [Fact]
        public void IsValid_DateAfterMinDate_ReturnsSuccess()
        {
            var model = new TestModel { StartDate = new DateOnly(2026, 1, 1) };
            var attribute = new MinDateAttribute("2000-01-01");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.StartDate, context);

            result.Should().Be(ValidationResult.Success);
        }

        [Fact]
        public void IsValid_DateBeforeMinDate_ReturnsError()
        {
            var model = new TestModel { StartDate = new DateOnly(1999, 12, 31) };
            var attribute = new MinDateAttribute("2000-01-01");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.StartDate, context);

            result.Should().NotBe(ValidationResult.Success);
            result!.ErrorMessage.Should().Contain("Date cannot be before 2000-01-01");
        }
    }
}