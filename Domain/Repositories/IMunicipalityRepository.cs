using Domain.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IMunicipalityRepository
    {
        Task<Municipality?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Municipality entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(Municipality entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(Municipality entity, CancellationToken cancellationToken = default);

        Task<IEnumerable<Municipality>> GetAllAsync(Guid? districtId = null, string? searchTerm = null, CancellationToken cancellationToken = default);
        Task<(IEnumerable<Municipality> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, Guid? districtId = null, CancellationToken cancellationToken = default);
    }
}