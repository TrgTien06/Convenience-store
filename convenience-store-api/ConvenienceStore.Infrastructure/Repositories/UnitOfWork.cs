using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    private IProductRepository? _products;
    private IOrderRepository? _orders;
    private IGenericRepository<Store>? _stores;
    private IGenericRepository<Customer>? _customers;
    private IGenericRepository<Category>? _categories;
    private IGenericRepository<Inventory>? _inventories;
    private IGenericRepository<ProductLot>? _productLots;
    private IGenericRepository<FlashSale>? _flashSales;
    private IGenericRepository<Staff>? _staff;
    private IGenericRepository<Return>? _returns;
    private IGenericRepository<CustomerAddress>? _customerAddresses;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products
        => _products ??= new ProductRepository(_context);

    public IOrderRepository Orders
        => _orders ??= new OrderRepository(_context);

    public IGenericRepository<Store> Stores
        => _stores ??= new GenericRepository<Store>(_context);

    public IGenericRepository<Customer> Customers
        => _customers ??= new GenericRepository<Customer>(_context);

    public IGenericRepository<Category> Categories
        => _categories ??= new GenericRepository<Category>(_context);

    public IGenericRepository<Inventory> Inventories
        => _inventories ??= new GenericRepository<Inventory>(_context);

    public IGenericRepository<ProductLot> ProductLots
        => _productLots ??= new GenericRepository<ProductLot>(_context);

    public IGenericRepository<FlashSale> FlashSales
        => _flashSales ??= new GenericRepository<FlashSale>(_context);

    public IGenericRepository<Staff> Staff
        => _staff ??= new GenericRepository<Staff>(_context);

    public IGenericRepository<Return> Returns
        => _returns ??= new GenericRepository<Return>(_context);

    public IGenericRepository<CustomerAddress> CustomerAddresses
        => _customerAddresses ??= new GenericRepository<CustomerAddress>(_context);

    private IGenericRepository<OrderItem>? _orderItems;
    public IGenericRepository<OrderItem> OrderItems =>
        _orderItems ??= new GenericRepository<OrderItem>(_context);

    private IGenericRepository<Coupon>? _coupons;
    public IGenericRepository<Coupon> Coupons =>
        _coupons ??= new GenericRepository<Coupon>(_context);

    private IGenericRepository<CouponUsage>? _couponUsages;
    public IGenericRepository<CouponUsage> CouponUsages =>
        _couponUsages ??= new GenericRepository<CouponUsage>(_context);

    private IGenericRepository<Wishlist>? _wishlists;
    public IGenericRepository<Wishlist> Wishlists =>
        _wishlists ??= new GenericRepository<Wishlist>(_context);

    private IGenericRepository<Notification>? _notifications;
    public IGenericRepository<Notification> Notifications =>
        _notifications ??= new GenericRepository<Notification>(_context);

    private IGenericRepository<AuditLog>? _auditLogs;
    public IGenericRepository<AuditLog> AuditLogs =>
        _auditLogs ??= new GenericRepository<AuditLog>(_context);

    private IGenericRepository<RefreshToken>? _refreshTokens;
    public IGenericRepository<RefreshToken> RefreshTokens =>
        _refreshTokens ??= new GenericRepository<RefreshToken>(_context);

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}