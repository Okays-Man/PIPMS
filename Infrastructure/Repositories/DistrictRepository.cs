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
    public class DistrictRepository : IDistrictRepository
    {
        private readonly AppDbContext _context;

        public DistrictRepository(AppDbContext context) { _context = context ?? throw new ArgumentNullException(nameof(context)); }

        public async Task<District?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await _context.Districts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task AddAsync(District entity, CancellationToken cancellationToken = default) => await _context.Districts.AddAsync(entity, cancellationToken);
        
        public Task UpdateAsync(District entity, CancellationToken cancellationToken = default) { _context.Districts.Update(entity); return Task.CompletedTask; }
        
        public Task DeleteAsync(District entity, CancellationToken cancellationToken = default) { _context.Districts.Remove(entity); return Task.CompletedTask; }

        public async Task<IEnumerable<District>> GetAllAsync(Guid? provinceId = null, string? searchTerm = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Districts.AsNoTracking().AsQueryable();
            if (provinceId.HasValue) query = query.Where(x => x.ProvinceId == provinceId.Value);
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));
            
            return await query.OrderBy(x => x.Name).ToListAsync(cancellationToken);
        }

        public async Task<(IEnumerable<District> Items, int TotalCount)> GetPaginatedAsync(int pageNumber, int pageSize, string? searchTerm = null, Guid? provinceId = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Districts.AsNoTracking().AsQueryable();
            if (provinceId.HasValue) query = query.Where(x => x.ProvinceId == provinceId.Value);
            
            if (!string.IsNullOrWhiteSpace(searchTerm)) query = query.Where(x => x.Name.StartsWith(searchTerm));

            var totalCount = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(x => x.Name).Skip((Math.Max(1, pageNumber) - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return (items, totalCount);
        }
    }
}