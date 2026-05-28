using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Lookups.Queries.GetReferenceData;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class ReferenceDataQueryService : IReferenceDataQueryService
    {
        private readonly AppDbContext _context;

        public ReferenceDataQueryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ReferenceDataDto> GetReferenceDataAsync(CancellationToken cancellationToken = default)
        {
            var provinces = await _context.Provinces.AsNoTracking()
                .Select(p => new LookupItemDto(p.Id, p.Name))
                .ToListAsync(cancellationToken);

            var districts = await _context.Districts.AsNoTracking()
                .Select(d => new LocationLookupItemDto(d.Id, d.ProvinceId, d.Name))
                .ToListAsync(cancellationToken);

            var municipalities = await _context.Municipalities.AsNoTracking()
                .Select(m => new LocationLookupItemDto(m.Id, m.DistrictId, m.Name))
                .ToListAsync(cancellationToken);

            var propertyTypes = await _context.PropertyTypes.AsNoTracking()
                .Select(pt => new LookupItemDto(pt.Id, pt.Name))
                .ToListAsync(cancellationToken);

            var constructionTypes = await _context.ConstructionTypes.AsNoTracking()
                .Select(ct => new LookupItemDto(ct.Id, ct.Name))
                .ToListAsync(cancellationToken);

            var riskTypes = await _context.RiskTypes.AsNoTracking()
                .Select(rt => new LookupItemDto(rt.Id, rt.Name))
                .ToListAsync(cancellationToken);

            return new ReferenceDataDto(
                Provinces: provinces,
                Districts: districts,
                Municipalities: municipalities,
                PropertyTypes: propertyTypes,
                ConstructionTypes: constructionTypes,
                RiskTypes: riskTypes
            );
        }
    }
}