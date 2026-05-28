using System;

namespace Web.ViewModels.Lookups.Municipality
{
    public class MunicipalityViewModel
    {
        public Guid Id { get; set; }
        public Guid DistrictId { get; set; }
        public string DistrictName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}