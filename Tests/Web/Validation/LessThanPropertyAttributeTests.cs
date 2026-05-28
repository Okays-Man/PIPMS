using Web.ViewModels.Validation;
using System.ComponentModel.DataAnnotations;

namespace Tests.Web.Validation
{
    public class LessThanPropertyAttributeTests
    {
        private class TestModel
        {
            public decimal SumInsuredAmount { get; set; }
            
            [LessThanProperty("SumInsuredAmount")]
            public decimal PremiumAmount { get; set; }
        }

        [Fact]
        public void IsValid_PremiumLessThanSumInsured_ReturnsSuccess()
        {
            var model = new TestModel { SumInsuredAmount = 1000m, PremiumAmount = 100m };
            var attribute = new LessThanPropertyAttribute("SumInsuredAmount");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.PremiumAmount, context);

            result.Should().Be(ValidationResult.Success);
        }

        [Fact]
        public void IsValid_PremiumGreaterThanSumInsured_ReturnsError()
        {
            var model = new TestModel { SumInsuredAmount = 1000m, PremiumAmount = 1100m };
            var attribute = new LessThanPropertyAttribute("SumInsuredAmount");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.PremiumAmount, context);

            result.Should().NotBe(ValidationResult.Success);
            result!.ErrorMessage.Should().Contain("Value must be less than SumInsuredAmount");
        }

        [Fact]
        public void IsValid_PremiumEqualsSumInsured_ReturnsError()
        {
            var model = new TestModel { SumInsuredAmount = 1000m, PremiumAmount = 1000m };
            var attribute = new LessThanPropertyAttribute("SumInsuredAmount");
            var context = new ValidationContext(model);

            var result = attribute.GetValidationResult(model.PremiumAmount, context);

            result.Should().NotBe(ValidationResult.Success);
        }
    }
}