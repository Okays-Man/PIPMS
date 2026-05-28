using Domain.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IProvinceRepository
    {
        Task<Province?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Province entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(Province entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(Province entity, CancellationToken cancellationToken = default);

        Task<IEnumerable<Province>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Province> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default);
    }
}