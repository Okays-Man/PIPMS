using System.Collections.Generic;
using Web.ViewModels.Pagination;

namespace Web.ViewModels.Lookups.PropertyType
{
    public class PropertyTypeIndexViewModel
    {
        public List<PropertyTypeViewModel> PropertyTypes { get; set; } = new List<PropertyTypeViewModel>();
        public PaginationInfoViewModel Pagination { get; set; } = new PaginationInfoViewModel();
        public string? SearchTerm { get; set; }
    }
}