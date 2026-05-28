using System;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Policies
{
    public class PolicyViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Policy Number")]
        public string PolicyNumber { get; set; } = string.Empty;

        [Display(Name = "Insured Name")]
        public string InsuredName { get; set; } = string.Empty;

        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } = string.Empty;

        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; } = string.Empty;

        [Display(Name = "Citizenship/ID Number")]
        public string CitizenshipNumber { get; set; } = string.Empty;

        [Display(Name = "Property Type")]
        public string PropertyTypeName { get; set; } = string.Empty;

        [Display(Name = "Construction Type")]
        public string ConstructionTypeName { get; set; } = string.Empty;

        [Display(Name = "Year Built")]
        public int YearBuilt { get; set; }

        [Display(Name = "Number of Floors")]
        public int NumberOfFloors { get; set; }

        [Display(Name = "Province")]
        public string ProvinceName { get; set; } = string.Empty;

        [Display(Name = "District")]
        public string DistrictName { get; set; } = string.Empty;

        [Display(Name = "Municipality")]
        public string MunicipalityName { get; set; } = string.Empty;

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [Display(Name = "Sum Insured")]
        [DataType(DataType.Currency)]
        public decimal SumInsuredAmount { get; set; }

        [Display(Name = "Premium Amount")]
        [DataType(DataType.Currency)]
        public decimal PremiumAmount { get; set; }

        [Display(Name = "Risk Type")]
        public string RiskTypeName { get; set; } = string.Empty;

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateOnly StartDate { get; set; }

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateOnly EndDate { get; set; }

        public string GoogleMapsApiKey { get; set; } = string.Empty;
    }
}