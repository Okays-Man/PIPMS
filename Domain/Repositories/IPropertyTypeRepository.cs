using Domain.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IPropertyTypeRepository
    {
        Task<PropertyType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(PropertyType entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(PropertyType entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(PropertyType entity, CancellationToken cancellationToken = default);

        Task<IEnumerable<PropertyType>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<(IEnumerable<PropertyType> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default);
    }
}