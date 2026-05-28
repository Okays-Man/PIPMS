using Web.ViewModels.Validation;
using System.ComponentModel.DataAnnotations;

namespace Tests.Web.Validation
{
    public class DateGreaterThanAttributeTests
    {
        private class TestModel
        {
            public DateOnly StartDate { get; set; }
            
            [DateGreaterThan("StartDate")]
            public DateOnly EndDate { get; set; }
        }

        [Fact]
        public void IsValid_EndDateAfterStartDate_ReturnsSuccess()
        {
            var model = new TestModel { StartDate = new DateOnly(2026, 1, 1), EndDate = new DateOnly(2026, 1, 2) };
            var attribute = new DateGreaterThanAttribute("StartDate");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.EndDate, context);

            result.Should().Be(ValidationResult.Success);
        }

        [Fact]
        public void IsValid_EndDateBeforeStartDate_ReturnsError()
        {
            var model = new TestModel { StartDate = new DateOnly(2026, 1, 2), EndDate = new DateOnly(2026, 1, 1) };
            var attribute = new DateGreaterThanAttribute("StartDate");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.EndDate, context);

            result.Should().NotBe(ValidationResult.Success);
            result!.ErrorMessage.Should().Contain("Date must be later than StartDate");
        }

        [Fact]
        public void IsValid_EndDateEqualsStartDate_ReturnsError()
        {
            var model = new TestModel { StartDate = new DateOnly(2026, 1, 1), EndDate = new DateOnly(2026, 1, 1) };
            var attribute = new DateGreaterThanAttribute("StartDate");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.EndDate, context);

            result.Should().NotBe(ValidationResult.Success);
        }
    }
}