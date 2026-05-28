using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Web.ViewModels.Dashboard
{
    public class DashboardIndexViewModel
    {
        public string GroupingType { get; set; } = "Province";

        public List<LocationStatisticViewModel> Statistics { get; set; } = new List<LocationStatisticViewModel>();
        public List<HeatmapPointViewModel> HeatmapPoints { get; set; } = new List<HeatmapPointViewModel>();

        public int TotalPolicies => Statistics.Sum(x => x.PolicyCount);
        public decimal TotalPremium => Statistics.Sum(x => x.TotalPremiumAmount);
        public string TopRegion => Statistics.OrderByDescending(x => x.PolicyCount).FirstOrDefault()?.GroupName ?? "N/A";

        public IEnumerable<SelectListItem> GroupingOptions { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Province", Text = "Province" },
            new SelectListItem { Value = "District", Text = "District" }
        };

        public string GoogleMapsApiKey { get; set; } = string.Empty;
    }
}