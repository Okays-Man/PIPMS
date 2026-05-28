using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Policies.Queries.GetPaginatedPolicies;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class PolicyReadService : IPolicyReadService
    {
        private readonly AppDbContext _context;

        public PolicyReadService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PaginatedResult<PolicySummaryDto>> GetPaginatedPolicySummariesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            Guid? provinceId = null,
            Guid? districtId = null,
            Guid? riskTypeId = null,
            string? cursor = null,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Policies.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(p => p.PolicyNumber.StartsWith(searchTerm) || p.InsuredPerson.Name.StartsWith(searchTerm));

            if (provinceId.HasValue) query = query.Where(p => p.Address.ProvinceId == provinceId.Value);
            if (districtId.HasValue) query = query.Where(p => p.Address.DistrictId == districtId.Value);
            if (riskTypeId.HasValue) query = query.Where(p => p.Risk.RiskTypeId == riskTypeId.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            if (!string.IsNullOrEmpty(cursor))
            {
                var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(cursor)).Split('|');
                if (decoded.Length == 2 && DateOnly.TryParse(decoded[0], out var lastDate) && DateTime.TryParse(decoded[1], out var lastCreatedAt))
                {
                    query = query.Where(p => p.Period.StartDate < lastDate || (p.Period.StartDate == lastDate && p.CreatedAt < lastCreatedAt));
                }
            }

            var items = await query
                .OrderByDescending(p => p.Period.StartDate)
                .ThenByDescending(p => p.CreatedAt)
                .Take(pageSize)
                .Select(p => new PolicySummaryDto(
                    p.Id,
                    p.PolicyNumber,
                    p.InsuredPerson.Name,
                    p.Address.ProvinceId,
                    p.Address.ProvinceName,
                    p.Address.DistrictId,
                    p.Address.DistrictName,
                    p.SumInsured.Amount,
                    p.PremiumAmount.Amount,
                    p.Risk.RiskTypeId,
                    p.Risk.RiskTypeName,
                    p.Period.StartDate,
                    p.Period.EndDate,
                    p.CreatedAt
                )).ToListAsync(cancellationToken);

            string? nextCursor = null;
            if (items.Count == pageSize)
            {
                var lastItem = items.Last();
                var cursorStr = $"{lastItem.StartDate:O}|{lastItem.CreatedAt:O}";
                nextCursor = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(cursorStr));
            }

            return new PaginatedResult<PolicySummaryDto>(items, totalCount, pageNumber, pageSize, nextCursor);
        }

        public async Task<IEnumerable<LocationStatisticDto>> GetStatisticsByProvinceAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Policies.AsNoTracking()
                .GroupBy(p => p.Address.ProvinceName)
                .Select(g => new LocationStatisticDto(g.Key, g.Count(), g.Sum(p => p.PremiumAmount.Amount)))
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<LocationStatisticDto>> GetStatisticsByDistrictAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Policies.AsNoTracking()
                .GroupBy(p => p.Address.DistrictName)
                .Select(g => new LocationStatisticDto(g.Key, g.Count(), g.Sum(p => p.PremiumAmount.Amount)))
                .ToListAsync(cancellationToken);
        }
    }
}