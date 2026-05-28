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
    public class RiskTypeRepository : IRiskTypeRepository
    {
        private readonly AppDbContext _context;

        public RiskTypeRepository(AppDbContext context) { _context = context ?? throw new ArgumentNullException(nameof(context)); }

        public async Task<RiskType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.RiskTypes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task AddAsync(RiskType entity, CancellationToken cancellationToken = default) => await _context.RiskTypes.AddAsync(entity, cancellationToken);
        
        public Task UpdateAsync(RiskType entity, CancellationToken cancellationToken = default) { _context.RiskTypes.Update(entity); return Task.CompletedTask; }
        
        public Task DeleteAsync(RiskType entity, CancellationToken cancellationToken = default) { _context.RiskTypes.Remove(entity); return Task.CompletedTask; }

        public async Task<IEnumerable<RiskType>> GetAllAsync(string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.RiskTypes.AsNoTracking().AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));
            
            return await query.OrderBy(x => x.Name).ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<RiskType> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.RiskTypes.AsNoTracking().AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(x => x.Name).Skip((Math.Max(1, pageNumber) - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (items, totalCount);
        }
    }
}