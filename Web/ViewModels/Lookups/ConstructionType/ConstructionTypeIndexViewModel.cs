using System.Collections.Generic;
using Web.ViewModels.Pagination;

namespace Web.ViewModels.Lookups.ConstructionType
{
    public class ConstructionTypeIndexViewModel
    {
        public List<ConstructionTypeViewModel> ConstructionTypes { get; set; } = new List<ConstructionTypeViewModel>();
        public PaginationInfoViewModel Pagination { get; set; } = new PaginationInfoViewModel();
        public string? SearchTerm { get; set; }
    }
}