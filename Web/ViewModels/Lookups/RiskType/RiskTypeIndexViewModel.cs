using System.Collections.Generic;
using Web.ViewModels.Pagination;

namespace Web.ViewModels.Lookups.RiskType
{
    public class RiskTypeIndexViewModel
    {
        public List<RiskTypeViewModel> RiskTypes { get; set; } = new List<RiskTypeViewModel>();
        public PaginationInfoViewModel Pagination { get; set; } = new PaginationInfoViewModel();
        public string? SearchTerm { get; set; }
    }
}