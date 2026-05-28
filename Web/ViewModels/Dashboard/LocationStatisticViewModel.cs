namespace Web.ViewModels.Dashboard
{
    public class LocationStatisticViewModel
    {
        public string GroupName { get; set; } = string.Empty;
        public int PolicyCount { get; set; }
        public decimal TotalPremiumAmount { get; set; }
    }
}