using Domain.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IDistrictRepository
    {
        Task<District?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(District entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(District entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(District entity, CancellationToken cancellationToken = default);

        Task<IEnumerable<District>> GetAllAsync(Guid? provinceId = null, string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<(IEnumerable<District> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, Guid? provinceId = null, CancellationToken cancellationToken = default);
    }
}