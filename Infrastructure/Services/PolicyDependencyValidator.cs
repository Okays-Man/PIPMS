using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Exceptions;
using Domain.Services;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class PolicyDependencyValidator : IPolicyDependencyValidator
    {
        private readonly AppDbContext _context;

        public PolicyDependencyValidator(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PolicyDependencies> ValidateAndGetDependenciesAsync(
            Guid provinceId, Guid districtId, Guid municipalityId,
            Guid propertyTypeId, Guid constructionTypeId, Guid riskTypeId,
            CancellationToken cancellationToken = default)
        {
            var province = await _context.Provinces.FindAsync(new object[] { provinceId }, cancellationToken);
            if (province == null) throw new DomainException("Invalid Province.");

            var district = await _context.Districts.FirstOrDefaultAsync(d => d.Id == districtId && d.ProvinceId == provinceId, cancellationToken);
            if (district == null) throw new DomainException("Invalid District.");

            var municipality = await _context.Municipalities.FirstOrDefaultAsync(m => m.Id == municipalityId && m.DistrictId == districtId, cancellationToken);
            if (municipality == null) throw new DomainException("Invalid Municipality.");

            var propertyType = await _context.PropertyTypes.FindAsync(new object[] { propertyTypeId }, cancellationToken);
            if (propertyType == null) throw new DomainException("Invalid Property Type.");

            var constructionType = await _context.ConstructionTypes.FindAsync(new object[] { constructionTypeId }, cancellationToken);
            if (constructionType == null) throw new DomainException("Invalid Construction Type.");

            var riskType = await _context.RiskTypes.FindAsync(new object[] { riskTypeId }, cancellationToken);
            if (riskType == null) throw new DomainException("Invalid Risk Type.");

            return new PolicyDependencies(
                province.Name, 
                district.Name, 
                municipality.Name, 
                propertyType.Name, 
                constructionType.Name, 
                riskType.Name
            );
        }
    }
}