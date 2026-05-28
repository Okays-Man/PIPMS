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
    public class PropertyTypeRepository : IPropertyTypeRepository
    {
        private readonly AppDbContext _context;

        public PropertyTypeRepository(AppDbContext context) { _context = context ?? throw new ArgumentNullException(nameof(context)); }

        public async Task<PropertyType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.PropertyTypes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task AddAsync(PropertyType entity, CancellationToken cancellationToken = default) => await _context.PropertyTypes.AddAsync(entity, cancellationToken);
        
        public Task UpdateAsync(PropertyType entity, CancellationToken cancellationToken = default) { _context.PropertyTypes.Update(entity); return Task.CompletedTask; }
        
        public Task DeleteAsync(PropertyType entity, CancellationToken cancellationToken = default) { _context.PropertyTypes.Remove(entity); return Task.CompletedTask; }

        public async Task<IEnumerable<PropertyType>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.PropertyTypes.AsNoTracking().AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));
            
            return await query.OrderBy(x => x.Name).ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<PropertyType> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.PropertyTypes.AsNoTracking().AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(x => x.Name).Skip((Math.Max(1, pageNumber) - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (items, totalCount);
        }
    }
}