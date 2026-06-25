using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
        => await _dbSet
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId && p.IsActive == 'Y')
            .OrderBy(p => p.Name)
            .ToListAsync();

    public async Task<Product?> GetBySkuAsync(string sku)
        => await _dbSet
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Sku == sku);

    public async Task<(IEnumerable<Product> Items, int TotalCount)> SearchAsync(
        string? keyword, int? categoryId, int page, int pageSize)
    {
        var query = _dbSet
            .Include(p => p.Category)
            .Where(p => p.IsActive == 'Y')
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(kw) ||
                p.Sku.ToLower().Contains(kw));
        }

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<Product>> GetActiveWithFlashSaleAsync(int storeId)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.FlashSales.Where(fs =>
                fs.IsActive == 'Y' &&
                fs.StoreId == storeId))
            .Include(p => p.Inventories.Where(i => i.StoreId == storeId))
            .Where(p => p.IsActive == 'Y')
            .ToListAsync();
}
