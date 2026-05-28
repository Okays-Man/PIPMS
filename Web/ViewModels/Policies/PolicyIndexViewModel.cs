using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Web.ViewModels.Pagination;

namespace Web.ViewModels.Policies
{
    public class PolicyIndexViewModel
    {
        public List<PolicySummaryViewModel> Policies { get; set; } = new List<PolicySummaryViewModel>();
        public PaginationInfoViewModel Pagination { get; set; } = new PaginationInfoViewModel();

        public string? SearchTerm { get; set; }
        public Guid? ProvinceId { get; set; }
        public Guid? DistrictId { get; set; }
        public Guid? RiskTypeId { get; set; }
        public string? Cursor { get; set; }

        public IEnumerable<SelectListItem> Provinces { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Districts { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> RiskTypes { get; set; } = new List<SelectListItem>();
    }
}