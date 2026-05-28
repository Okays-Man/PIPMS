using System.Linq;
using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings
{
    public static class PolicyMapper
    {
        public static PolicyDto ToDto(this Policy policy)
        {
            return new PolicyDto(
                Id: policy.Id,
                PolicyNumber: policy.PolicyNumber,
                InsuredName: policy.InsuredPerson.Name,
                ContactNumber: policy.InsuredPerson.ContactNumber.Value,
                EmailAddress: policy.InsuredPerson.Email.Value,
                CitizenshipNumber: policy.InsuredPerson.CitizenshipNumber,
                PropertyTypeId: policy.PropertyDetails.PropertyTypeId,
                PropertyTypeName: policy.PropertyDetails.PropertyTypeName,
                ConstructionTypeId: policy.PropertyDetails.ConstructionTypeId,
                ConstructionTypeName: policy.PropertyDetails.ConstructionTypeName,
                YearBuilt: policy.PropertyDetails.YearBuilt,
                NumberOfFloors: policy.PropertyDetails.NumberOfFloors,
                ProvinceId: policy.Address.ProvinceId,
                ProvinceName: policy.Address.ProvinceName,
                DistrictId: policy.Address.DistrictId,
                DistrictName: policy.Address.DistrictName,
                MunicipalityId: policy.Address.MunicipalityId,
                MunicipalityName: policy.Address.MunicipalityName,
                Latitude: policy.Location.Latitude,
                Longitude: policy.Location.Longitude,
                SumInsuredAmount: policy.SumInsured.Amount,
                PremiumAmount: policy.PremiumAmount.Amount,
                RiskTypeId: policy.Risk.RiskTypeId,
                RiskTypeName: policy.Risk.RiskTypeName,
                StartDate: policy.Period.StartDate,
                EndDate: policy.Period.EndDate,
                CreatedBy: policy.CreatedBy,
                CreatedAt: policy.CreatedAt,
                UpdatedBy: policy.UpdatedBy,
                UpdatedAt: policy.UpdatedAt
            );
        }

        public static PolicySummaryDto ToSummaryDto(this Policy policy)
        {
            return new PolicySummaryDto(
                Id: policy.Id,
                PolicyNumber: policy.PolicyNumber,
                InsuredName: policy.InsuredPerson.Name,
                ProvinceId: policy.Address.ProvinceId,
                ProvinceName: policy.Address.ProvinceName,
                DistrictId: policy.Address.DistrictId,
                DistrictName: policy.Address.DistrictName,
                SumInsuredAmount: policy.SumInsured.Amount,
                PremiumAmount: policy.PremiumAmount.Amount,
                RiskTypeId: policy.Risk.RiskTypeId,
                RiskTypeName: policy.Risk.RiskTypeName,
                StartDate: policy.Period.StartDate,
                EndDate: policy.Period.EndDate,
                CreatedAt: policy.CreatedAt
            );
        }
    }
}