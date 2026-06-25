using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Repositories;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    public async Task<Order?> GetWithDetailsAsync(int orderId)
        => await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.Store)
            .Include(o => o.DeliveryAddress)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

    public async Task<(IEnumerable<Order> Items, int TotalCount)> GetByCustomerAsync(
        int customerId, int page, int pageSize)
    {
        var query = _dbSet
            .Include(o => o.Customer)
            .Include(o => o.Store)
            .Include(o => o.OrderItems)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(IEnumerable<Order> Items, int TotalCount)> GetByStoreAsync(
        int storeId, string? status, int page, int pageSize)
    {
        var query = _dbSet
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
            .Where(o => o.StoreId == storeId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status);

        query = query.OrderByDescending(o => o.CreatedAt);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}