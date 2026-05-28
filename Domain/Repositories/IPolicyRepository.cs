using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IPolicyRepository
    {
        Task AddAsync(Policy policy, CancellationToken cancellationToken = default);
        Task UpdateAsync(Policy policy, CancellationToken cancellationToken = default);
        Task DeleteAsync(Policy policy, CancellationToken cancellationToken = default);

        Task<Policy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Policy?> GetByPolicyNumberAsync(string policyNumber, CancellationToken cancellationToken = default);

        Task<(IEnumerable<Policy> Items, int TotalCount)> GetPaginatedPoliciesAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            Guid? provinceId = null,
            Guid? districtId = null,
            Guid? riskTypeId = null,
            string? cursor = null,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<Policy>> GetAllLocationsAsync(CancellationToken cancellationToken = default);

    }
}