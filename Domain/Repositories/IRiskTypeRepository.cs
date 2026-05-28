using Domain.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IRiskTypeRepository
    {
        Task<RiskType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(RiskType entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(RiskType entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(RiskType entity, CancellationToken cancellationToken = default);

        Task<IEnumerable<RiskType>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<(IEnumerable<RiskType> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default);
    }
}