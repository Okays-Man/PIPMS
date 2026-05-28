using System;

namespace Web.ViewModels.Lookups.District
{
    public class DistrictViewModel
    {
        public Guid Id { get; set; }
        public Guid ProvinceId { get; set; }
        public string ProvinceName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}