using System;

namespace Application.Common.Caching
{
    public static class CacheKeys
    {
        public const string Prefix = "pipms_";

        public static class Tags
        {
            public const string ConstructionTypes = "tag_ct";
            public const string Districts = "tag_dist";
            public const string Municipalities = "tag_mun";
            public const string PropertyTypes = "tag_pt";
            public const string Provinces = "tag_prov";
            public const string RiskTypes = "tag_rt";
            public const string ReferenceData = "tag_ref";
            public const string Policies = "tag_pol";
            public const string Dashboard = "tag_dashboard";
        }

        public static string ConstructionTypeById(Guid id) => $"{Prefix}ct_{id}";
        public static string ConstructionTypesAll(string? searchTerm = null) => $"{Prefix}ct_all_{searchTerm}";

        public static string DistrictById(Guid id) => $"{Prefix}dist_{id}";
        public static string DistrictsAll(Guid? prov, string? searchTerm = null) => $"{Prefix}dist_all_{prov}_{searchTerm}";

        public static string MunicipalityById(Guid id) => $"{Prefix}mun_{id}";
        public static string MunicipalitiesAll(Guid? dist, string? searchTerm = null) => $"{Prefix}mun_all_{dist}_{searchTerm}";

        public static string PropertyTypeById(Guid id) => $"{Prefix}pt_{id}";
        public static string PropertyTypesAll(string? searchTerm = null) => $"{Prefix}pt_all_{searchTerm}";

        public static string ProvinceById(Guid id) => $"{Prefix}prov_{id}";
        public static string ProvincesAll(string? searchTerm = null) => $"{Prefix}prov_all_{searchTerm}";

        public static string RiskTypeById(Guid id) => $"{Prefix}rt_{id}";
        public static string RiskTypesAll(string? searchTerm = null) => $"{Prefix}rt_all_{searchTerm}";

        public const string ReferenceData = $"{Prefix}ref_data";

        public const string PolicyDistrictStats = $"{Prefix}pol_dist_stats";
        public const string PolicyProvinceStats = $"{Prefix}pol_prov_stats";
        public const string PolicyLocations = $"{Prefix}pol_locations";

        public static string PolicyPaginated(int p, int s, Guid? prov, Guid? dist, Guid? risk, string? cursor = null) => $"{Prefix}pol_page_{p}_{cursor}_{s}_{prov}_{dist}_{risk}";
        public static string PolicyById(Guid id) => $"{Prefix}pol_{id}";
        public static string PolicyByNumber(string no) => $"{Prefix}pol_no_{no}";

        public const string OutboxPending = $"{Prefix}outbox_pending";
    }
}