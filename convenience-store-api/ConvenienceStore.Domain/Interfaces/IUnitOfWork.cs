using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
    IGenericRepository<Store> Stores { get; }
    IGenericRepository<Customer> Customers { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Inventory> Inventories { get; }
    IGenericRepository<ProductLot> ProductLots { get; }
    IGenericRepository<FlashSale> FlashSales { get; }
    IGenericRepository<Staff> Staff { get; }
    IGenericRepository<Return> Returns { get; }
    IGenericRepository<CustomerAddress> CustomerAddresses { get; }
    IGenericRepository<OrderItem> OrderItems { get; }
    IGenericRepository<Coupon> Coupons { get; }
    IGenericRepository<CouponUsage> CouponUsages { get; }
    IGenericRepository<Wishlist> Wishlists { get; }
    IGenericRepository<Notification> Notifications { get; }
    IGenericRepository<AuditLog> AuditLogs { get; }
    IGenericRepository<RefreshToken> RefreshTokens { get; }
    Task<int> SaveChangesAsync();
}
