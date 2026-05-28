using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Web.ViewModels.Validation
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class YearBuiltRangeAttribute : ValidationAttribute, IClientModelValidator
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is int yearBuilt)
            {
                int maxYear = DateTime.UtcNow.Year + 1;
                if (yearBuilt < 1800 || yearBuilt > maxYear)
                {
                    return new ValidationResult(ErrorMessage ?? $"Year built must be between 1800 and {maxYear}.");
                }
            }
            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            int maxYear = DateTime.UtcNow.Year + 1;
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-yearbuiltrange", ErrorMessage ?? $"Year built must be between 1800 and {maxYear}.");
            MergeAttribute(context.Attributes, "data-val-yearbuiltrange-min", "1800");
            MergeAttribute(context.Attributes, "data-val-yearbuiltrange-max", maxYear.ToString());
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key))
            {
                attributes.Add(key, value);
            }
        }
    }
}