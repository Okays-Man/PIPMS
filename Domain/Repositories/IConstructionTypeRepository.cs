using Domain.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IConstructionTypeRepository
    {
        Task<ConstructionType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(ConstructionType entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(ConstructionType entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(ConstructionType entity, CancellationToken cancellationToken = default);

        Task<IEnumerable<ConstructionType>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<(IEnumerable<ConstructionType> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default);
    }
}