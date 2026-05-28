using System.Collections.Generic;
using Web.ViewModels.Pagination;

namespace Web.ViewModels.Lookups.Province
{
    public class ProvinceIndexViewModel
    {
        public List<ProvinceViewModel> Provinces { get; set; } = new List<ProvinceViewModel>();
        public PaginationInfoViewModel Pagination { get; set; } = new PaginationInfoViewModel();
        public string? SearchTerm { get; set; }
    }
}