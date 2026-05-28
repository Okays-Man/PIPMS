using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.ViewModels.Lookups.Municipality
{
    public class MunicipalityFormViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Municipality Name is required.")]
        [Display(Name = "Municipality Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "District is required.")]
        [Display(Name = "District")]
        public Guid DistrictId { get; set; }

        public IEnumerable<SelectListItem> Districts { get; set; } = new List<SelectListItem>();
    }
}