using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.ViewModels.Lookups.District
{
    public class DistrictFormViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "District Name is required.")]
        [Display(Name = "District Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Province is required.")]
        [Display(Name = "Province")]
        public Guid ProvinceId { get; set; }

        public IEnumerable<SelectListItem> Provinces { get; set; } = new List<SelectListItem>();
    }
}