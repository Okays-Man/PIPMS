using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class PolicyRepository : IPolicyRepository
    {
        private readonly AppDbContext _context;

        public PolicyRepository(AppDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));

        public async Task AddAsync(Policy policy, CancellationToken cancellationToken = default) => await _context.Policies.AddAsync(policy, cancellationToken);

        public Task UpdateAsync(Policy policy, CancellationToken cancellationToken = default)
        {
            _context.Policies.Update(policy);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Policy policy, CancellationToken cancellationToken = default)
        {
            _context.Policies.Remove(policy);
            return Task.CompletedTask;
        }

        public async Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.Policies.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        public async Task<Policy?> GetByPolicyNumberAsync(string policyNumber, CancellationToken cancellationToken = default) =>
            await _context.Policies.FirstOrDefaultAsync(p => p.PolicyNumber == policyNumber, cancellationToken);

        public async Task<(IEnumerable<Policy> Items, int TotalCount)> GetPaginatedPoliciesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            Guid? provinceId = null,
            Guid? districtId = null,
            Guid? riskTypeId = null,
            string? cursor = null,
            CancellationToken cancellationToken = default)
        {
            var actualPageSize = Math.Min(Math.Max(1, pageSize), 100);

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
                .Take(actualPageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<IEnumerable<Policy>> GetAllLocationsAsync(CancellationToken cancellationToken = default) =>
            await _context.Policies.AsNoTracking().ToListAsync(cancellationToken);


    }
}