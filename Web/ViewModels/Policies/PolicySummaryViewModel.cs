using System;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Policies
{
    public class PolicySummaryViewModel
    {
        public Guid Id { get; set; }
        
        [Display(Name = "Policy Number")]
        public string PolicyNumber { get; set; } = string.Empty;
        
        [Display(Name = "Insured Name")]
        public string InsuredName { get; set; } = string.Empty;
        
        [Display(Name = "Province")]
        public string ProvinceName { get; set; } = string.Empty;
        
        [Display(Name = "District")]
        public string DistrictName { get; set; } = string.Empty;
        
        [Display(Name = "Sum Insured")]
        [DataType(DataType.Currency)]
        public decimal SumInsuredAmount { get; set; }
        
        [Display(Name = "Premium")]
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
    }
}