using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Domain.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetWithDetailsAsync(int orderId);
    Task<(IEnumerable<Order> Items, int TotalCount)> GetByCustomerAsync(
        int customerId, int page, int pageSize);
    Task<(IEnumerable<Order> Items, int TotalCount)> GetByStoreAsync(
        int storeId, string? status, int page, int pageSize);
}
