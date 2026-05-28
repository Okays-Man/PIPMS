using System;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Lookups.ConstructionType
{
    public class ConstructionTypeFormViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Construction Type Name is required.")]
        [Display(Name = "Construction Type Name")]
        public string Name { get; set; } = string.Empty;
    }
}