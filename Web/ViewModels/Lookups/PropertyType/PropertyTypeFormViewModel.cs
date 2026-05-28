using System;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Lookups.PropertyType
{
    public class PropertyTypeFormViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Property Type Name is required.")]
        [Display(Name = "Property Type Name")]
        public string Name { get; set; } = string.Empty;
    }
}