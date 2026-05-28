using System;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Lookups.RiskType
{
    public class RiskTypeFormViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Risk Type Name is required.")]
        [Display(Name = "Risk Type Name")]
        public string Name { get; set; } = string.Empty;
    }
}