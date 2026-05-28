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
    public class ConstructionTypeRepository : IConstructionTypeRepository
    {
        private readonly AppDbContext _context;

        public ConstructionTypeRepository(AppDbContext context) { _context = context ?? throw new ArgumentNullException(nameof(context)); }

        public async Task<ConstructionType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.ConstructionTypes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task AddAsync(ConstructionType entity, CancellationToken cancellationToken = default) => await _context.ConstructionTypes.AddAsync(entity, cancellationToken);
        
        public Task UpdateAsync(ConstructionType entity, CancellationToken cancellationToken = default) { _context.ConstructionTypes.Update(entity); return Task.CompletedTask; }
        
        public Task DeleteAsync(ConstructionType entity, CancellationToken cancellationToken = default) { _context.ConstructionTypes.Remove(entity); return Task.CompletedTask; }

        public async Task<IEnumerable<ConstructionType>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.ConstructionTypes.AsNoTracking().AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));
            
            return await query.OrderBy(x => x.Name).ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<ConstructionType> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.ConstructionTypes.AsNoTracking().AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(x => x.Name).Skip((Math.Max(1, pageNumber) - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (items, totalCount);
        }
    }
}