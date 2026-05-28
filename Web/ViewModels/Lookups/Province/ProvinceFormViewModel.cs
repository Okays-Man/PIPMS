using System;
using System.ComponentModel.DataAnnotations;

namespace Web.ViewModels.Lookups.Province
{
    public class ProvinceFormViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Province Name is required.")]
        [Display(Name = "Province Name")]
        public string Name { get; set; } = string.Empty;
    }
}