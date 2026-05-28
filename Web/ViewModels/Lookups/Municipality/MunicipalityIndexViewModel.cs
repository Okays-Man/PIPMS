using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.ViewModels.Pagination;

namespace Web.ViewModels.Lookups.Municipality
{
    public class MunicipalityIndexViewModel
    {
        public List<MunicipalityViewModel> Municipalities { get; set; } = new List<MunicipalityViewModel>();
        public PaginationInfoViewModel Pagination { get; set; } = new PaginationInfoViewModel();
        
        public string? SearchTerm { get; set; }
        public Guid? DistrictId { get; set; }
        
        public IEnumerable<SelectListItem> Districts { get; set; } = new List<SelectListItem>();
    }
}