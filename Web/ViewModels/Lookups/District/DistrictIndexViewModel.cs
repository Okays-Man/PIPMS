using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.ViewModels.Pagination;

namespace Web.ViewModels.Lookups.District
{
    public class DistrictIndexViewModel
    {
        public List<DistrictViewModel> Districts { get; set; } = new List<DistrictViewModel>();
        public PaginationInfoViewModel Pagination { get; set; } = new PaginationInfoViewModel();
        
        public string? SearchTerm { get; set; }
        public Guid? ProvinceId { get; set; }
        
        public IEnumerable<SelectListItem> Provinces { get; set; } = new List<SelectListItem>();
    }
}