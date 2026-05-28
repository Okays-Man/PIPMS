using Web.ViewModels.Validation;
using System.ComponentModel.DataAnnotations;

namespace Tests.Web.Validation
{
    public class YearBuiltRangeAttributeTests
    {
        private class TestModel
        {
            [YearBuiltRange]
            public int YearBuilt { get; set; }
        }

        [Fact]
        public void IsValid_ValidYear_ReturnsSuccess()
        {
            var model = new TestModel { YearBuilt = 2020 };
            var attribute = new YearBuiltRangeAttribute();
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.YearBuilt, context);

            result.Should().Be(ValidationResult.Success);
        }

        [Fact]
        public void IsValid_YearBefore1800_ReturnsError()
        {
            var model = new TestModel { YearBuilt = 1799 };
            var attribute = new YearBuiltRangeAttribute();
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.YearBuilt, context);

            result.Should().NotBe(ValidationResult.Success);
        }

        [Fact]
        public void IsValid_YearInFuture_ReturnsError()
        {
            var model = new TestModel { YearBuilt = DateTime.UtcNow.Year + 2 };
            var attribute = new YearBuiltRangeAttribute();
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.YearBuilt, context);

            result.Should().NotBe(ValidationResult.Success);
        }
    }
}