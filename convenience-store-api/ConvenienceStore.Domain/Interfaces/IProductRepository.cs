using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Domain.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
    Task<Product?> GetBySkuAsync(string sku);
    Task<(IEnumerable<Product> Items, int TotalCount)> SearchAsync(
        string? keyword, int? categoryId, int page, int pageSize);
    Task<IEnumerable<Product>> GetActiveWithFlashSaleAsync(int storeId);
}
