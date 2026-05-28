using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.ViewModels.Validation;

namespace Web.ViewModels.Policies
{
    public class PolicyFormViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Policy Number is required.")]
        [Display(Name = "Policy Number")]
        public string PolicyNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Insured Name is required.")]
        [Display(Name = "Insured Name")]
        public string InsuredName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact Number is required.")]
        [RegularExpression(@"^[+]*[0-9]{1,4}?[-\s./0-9]*$", ErrorMessage = "Invalid contact number format.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Citizenship/ID Number is required.")]
        [Display(Name = "Citizenship/ID Number")]
        public string CitizenshipNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Property Type is required.")]
        [Display(Name = "Property Type")]
        public Guid PropertyTypeId { get; set; }

        [Required(ErrorMessage = "Construction Type is required.")]
        [Display(Name = "Construction Type")]
        public Guid ConstructionTypeId { get; set; }

        [Required(ErrorMessage = "Year Built is required.")]
        [YearBuiltRange(ErrorMessage = "Invalid year built.")]
        [Display(Name = "Year Built")]
        public int YearBuilt { get; set; }

        [Required(ErrorMessage = "Number of Floors is required.")]
        [Range(1, 200, ErrorMessage = "Number of floors must be at least 1.")]
        [Display(Name = "Number of Floors")]
        public int NumberOfFloors { get; set; }

        [Required(ErrorMessage = "Province is required.")]
        [Display(Name = "Province")]
        public Guid ProvinceId { get; set; }

        [Required(ErrorMessage = "District is required.")]
        [Display(Name = "District")]
        public Guid DistrictId { get; set; }

        [Required(ErrorMessage = "Municipality is required.")]
        [Display(Name = "Municipality")]
        public Guid MunicipalityId { get; set; }

        [Required(ErrorMessage = "Latitude is required. Please select a location on the map.")]
        [Range(-90.0, 90.0, ErrorMessage = "Latitude must be between -90 and 90.")]
        public double Latitude { get; set; }

        [Required(ErrorMessage = "Longitude is required. Please select a location on the map.")]
        [Range(-180.0, 180.0, ErrorMessage = "Longitude must be between -180 and 180.")]
        public double Longitude { get; set; }

        [Required(ErrorMessage = "Sum Insured Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Sum insured must be greater than zero.")]
        [Display(Name = "Sum Insured (NPR)")]
        public decimal SumInsuredAmount { get; set; }

        [Required(ErrorMessage = "Premium Amount is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Premium amount cannot be negative.")]
        [LessThanProperty("SumInsuredAmount", ErrorMessage = "Premium amount must be less than the total sum insured.")]
        [Display(Name = "Premium Amount (NPR)")]
        public decimal PremiumAmount { get; set; }

        [Required(ErrorMessage = "Risk Type is required.")]
        [Display(Name = "Risk Type")]
        public Guid RiskTypeId { get; set; }

        [Required(ErrorMessage = "Policy Start Date is required.")]
        [DataType(DataType.Date)]
        [MinDate("2000-01-01", ErrorMessage = "Policy start date cannot be before year 2000.")]
        [Display(Name = "Start Date")]
        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Required(ErrorMessage = "Policy End Date is required.")]
        [DataType(DataType.Date)]
        [DateGreaterThan("StartDate", ErrorMessage = "Policy end date must be after the start date.")]
        [Display(Name = "End Date")]
        public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today).AddYears(1);

        public IEnumerable<SelectListItem> Provinces { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Districts { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Municipalities { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> PropertyTypes { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> ConstructionTypes { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> RiskTypes { get; set; } = new List<SelectListItem>();

        public string GoogleMapsApiKey { get; set; } = string.Empty;
    }
}