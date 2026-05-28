using Domain.Entities.Lookups;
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
    public class MunicipalityRepository : IMunicipalityRepository
    {
        private readonly AppDbContext _context;

        public MunicipalityRepository(AppDbContext context) { _context = context ?? throw new ArgumentNullException(nameof(context)); }

        public async Task<Municipality?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.Municipalities.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task AddAsync(Municipality entity, CancellationToken cancellationToken = default) => await _context.Municipalities.AddAsync(entity, cancellationToken);
        
        public Task UpdateAsync(Municipality entity, CancellationToken cancellationToken = default) { _context.Municipalities.Update(entity); return Task.CompletedTask; }
        
        public Task DeleteAsync(Municipality entity, CancellationToken cancellationToken = default) { _context.Municipalities.Remove(entity); return Task.CompletedTask; }

        public async Task<IEnumerable<Municipality>> GetAllAsync(Guid? districtId = null, string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Municipalities.AsNoTracking().AsQueryable();
            if (districtId.HasValue) query = query.Where(x => x.DistrictId == districtId.Value);
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));
            
            return await query.OrderBy(x => x.Name).ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<Municipality> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, Guid? districtId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Municipalities.AsNoTracking().AsQueryable();
            if (districtId.HasValue) query = query.Where(x => x.DistrictId == districtId.Value);
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(x => x.Name).Skip((Math.Max(1, pageNumber) - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (items, totalCount);
        }
    }
}