using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Domain.Entities;

namespace ConvenienceStore.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Staff> Staff => Set<Staff>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<ProductLot> ProductLots => Set<ProductLot>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Return> Returns => Set<Return>();
    public DbSet<FlashSale> FlashSales => Set<FlashSale>();
    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponUsage> CouponUsages => Set<CouponUsage>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // ===== TABLE MAPPING =====
        modelBuilder.Entity<Store>().ToTable("STORES").HasKey(e => e.StoreId);
        modelBuilder.Entity<Customer>().ToTable("CUSTOMERS").HasKey(e => e.CustomerId);
        modelBuilder.Entity<CustomerAddress>().ToTable("CUSTOMER_ADDRESSES").HasKey(e => e.AddressId);
        modelBuilder.Entity<Category>().ToTable("CATEGORIES").HasKey(e => e.CategoryId);
        modelBuilder.Entity<Product>().ToTable("PRODUCTS").HasKey(e => e.ProductId);
        modelBuilder.Entity<Staff>().ToTable("STAFF").HasKey(e => e.StaffId);
        modelBuilder.Entity<Inventory>().ToTable("INVENTORIES").HasKey(e => e.InventoryId);
        modelBuilder.Entity<ProductLot>().ToTable("PRODUCT_LOTS").HasKey(e => e.LotId);
        modelBuilder.Entity<Order>().ToTable("ORDERS").HasKey(e => e.OrderId);
        modelBuilder.Entity<OrderItem>().ToTable("ORDER_ITEMS").HasKey(e => e.OrderItemId);
        modelBuilder.Entity<Return>().ToTable("RETURNS").HasKey(e => e.ReturnId);
        modelBuilder.Entity<FlashSale>().ToTable("FLASH_SALES").HasKey(e => e.FlashSaleId);
        modelBuilder.Entity<RefreshToken>().ToTable("REFRESH_TOKENS").HasKey(e => e.RefreshTokenId);
        modelBuilder.Entity<Coupon>().ToTable("COUPONS").HasKey(e => e.CouponId);
        modelBuilder.Entity<CouponUsage>().ToTable("COUPON_USAGES").HasKey(e => e.CouponUsageId);
        modelBuilder.Entity<Wishlist>().ToTable("WISHLISTS").HasKey(e => e.WishlistId);
        modelBuilder.Entity<Notification>().ToTable("NOTIFICATIONS").HasKey(e => e.NotificationId);
        modelBuilder.Entity<AuditLog>().ToTable("AUDIT_LOGS").HasKey(e => e.AuditLogId);

        // ===== COLUMN MAPPING =====

        // Store
        modelBuilder.Entity<Store>(e =>
        {
            e.Property(s => s.StoreId).HasColumnName("STORE_ID").ValueGeneratedOnAdd();
            e.Property(s => s.Name).HasColumnName("NAME").HasMaxLength(200);
            e.Property(s => s.Address).HasColumnName("ADDRESS").HasMaxLength(500);
            e.Property(s => s.Phone).HasColumnName("PHONE").HasMaxLength(20);
            e.Property(s => s.Lat).HasColumnName("LAT").HasColumnType("decimal(10,7)");
            e.Property(s => s.Lng).HasColumnName("LNG").HasColumnType("decimal(10,7)");
            e.Property(s => s.OpenTime).HasColumnName("OPEN_TIME").HasMaxLength(10);
            e.Property(s => s.CloseTime).HasColumnName("CLOSE_TIME").HasMaxLength(10);
            e.Property(s => s.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1);
        });

        // Customer
        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.CustomerId).HasColumnName("CUSTOMER_ID").ValueGeneratedOnAdd();
            e.Property(c => c.FullName).HasColumnName("FULL_NAME").HasMaxLength(200);
            e.Property(c => c.Phone).HasColumnName("PHONE").HasMaxLength(20);
            e.Property(c => c.Email).HasColumnName("EMAIL").HasMaxLength(200);
            e.Property(c => c.PasswordHash).HasColumnName("PASSWORD_HASH").HasMaxLength(500);
            e.Property(c => c.LoyaltyPoints).HasColumnName("LOYALTY_POINTS");
            e.Property(c => c.CreatedAt).HasColumnName("CREATED_AT");
            e.Property(c => c.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1);
            e.Property(c => c.Gender).HasColumnName("GENDER").HasMaxLength(1);
            e.Property(c => c.DateOfBirth).HasColumnName("DATE_OF_BIRTH");
            e.Property(c => c.Address).HasColumnName("ADDRESS").HasMaxLength(500);
        });

        // CustomerAddress
        modelBuilder.Entity<CustomerAddress>(e =>
        {
            e.Property(a => a.AddressId).HasColumnName("ADDRESS_ID").ValueGeneratedOnAdd();
            e.Property(a => a.CustomerId).HasColumnName("CUSTOMER_ID");
            e.Property(a => a.Label).HasColumnName("LABEL").HasMaxLength(50);
            e.Property(a => a.Street).HasColumnName("STREET").HasMaxLength(300);
            e.Property(a => a.District).HasColumnName("DISTRICT").HasMaxLength(100);
            e.Property(a => a.City).HasColumnName("CITY").HasMaxLength(100);
            e.Property(a => a.Lat).HasColumnName("LAT").HasColumnType("decimal(10,7)");
            e.Property(a => a.Lng).HasColumnName("LNG").HasColumnType("decimal(10,7)");
            e.Property(a => a.IsDefault).HasColumnName("IS_DEFAULT").HasMaxLength(1);
        });

        // Category
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.CategoryId).HasColumnName("CATEGORY_ID").ValueGeneratedOnAdd();
            e.Property(c => c.Name).HasColumnName("NAME").HasMaxLength(200);
            e.Property(c => c.ParentId).HasColumnName("PARENT_ID");
            e.Property(c => c.IsPerishable).HasColumnName("IS_PERISHABLE").HasMaxLength(1);
            e.Property(c => c.AllowReturn).HasColumnName("ALLOW_RETURN").HasMaxLength(1);
        });

        // Product
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.ProductId).HasColumnName("PRODUCT_ID").ValueGeneratedOnAdd();
            e.Property(p => p.Sku).HasColumnName("SKU").HasMaxLength(50);
            e.Property(p => p.Name).HasColumnName("NAME").HasMaxLength(300);
            e.Property(p => p.CategoryId).HasColumnName("CATEGORY_ID");
            e.Property(p => p.UnitPrice).HasColumnName("UNIT_PRICE");
            e.Property(p => p.CostPrice).HasColumnName("COST_PRICE");
            e.Property(p => p.Unit).HasColumnName("UNIT").HasMaxLength(30);
            e.Property(p => p.Description).HasColumnName("DESCRIPTION").HasMaxLength(1000);
            e.Property(p => p.ImageUrl).HasColumnName("IMAGE_URL").HasMaxLength(500);
            e.Property(p => p.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1);
        });

        // Staff
        modelBuilder.Entity<Staff>(e =>
        {
            e.Property(s => s.StaffId).HasColumnName("STAFF_ID").ValueGeneratedOnAdd();
            e.Property(s => s.FullName).HasColumnName("FULL_NAME").HasMaxLength(200);
            e.Property(s => s.Phone).HasColumnName("PHONE").HasMaxLength(20);
            e.Property(s => s.Email).HasColumnName("EMAIL").HasMaxLength(200);
            e.Property(s => s.PasswordHash).HasColumnName("PASSWORD_HASH").HasMaxLength(500);
            e.Property(s => s.Role).HasColumnName("ROLE").HasMaxLength(30);
            e.Property(s => s.StoreId).HasColumnName("STORE_ID");
            e.Property(s => s.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1);
        });

        // Inventory
        modelBuilder.Entity<Inventory>(e =>
        {
            e.Property(i => i.InventoryId).HasColumnName("INVENTORY_ID").ValueGeneratedOnAdd();
            e.Property(i => i.ProductId).HasColumnName("PRODUCT_ID");
            e.Property(i => i.StoreId).HasColumnName("STORE_ID");
            e.Property(i => i.Quantity).HasColumnName("QUANTITY");
            e.Property(i => i.LowStockThreshold).HasColumnName("LOW_STOCK_THRESHOLD");
            e.Property(i => i.LastUpdated).HasColumnName("LAST_UPDATED");
        });

        // ProductLot
        modelBuilder.Entity<ProductLot>(e =>
        {
            e.Property(l => l.LotId).HasColumnName("LOT_ID").ValueGeneratedOnAdd();
            e.Property(l => l.ProductId).HasColumnName("PRODUCT_ID");
            e.Property(l => l.StoreId).HasColumnName("STORE_ID");
            e.Property(l => l.LotNumber).HasColumnName("LOT_NUMBER").HasMaxLength(50);
            e.Property(l => l.MfgDate).HasColumnName("MFG_DATE");
            e.Property(l => l.ExpDate).HasColumnName("EXP_DATE");
            e.Property(l => l.Quantity).HasColumnName("QUANTITY");
            e.Property(l => l.RemainingQty).HasColumnName("REMAINING_QTY");
            e.Property(l => l.ImportDate).HasColumnName("IMPORT_DATE");
        });

        // Order
        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.OrderId).HasColumnName("ORDER_ID").ValueGeneratedOnAdd();
            e.Property(o => o.CustomerId).HasColumnName("CUSTOMER_ID");
            e.Property(o => o.StoreId).HasColumnName("STORE_ID");
            e.Property(o => o.OrderType).HasColumnName("ORDER_TYPE").HasMaxLength(20);
            e.Property(o => o.Status).HasColumnName("STATUS").HasMaxLength(20);
            e.Property(o => o.Subtotal).HasColumnName("SUBTOTAL");
            e.Property(o => o.ShippingFee).HasColumnName("SHIPPING_FEE");
            e.Property(o => o.DiscountAmount).HasColumnName("DISCOUNT_AMOUNT");
            e.Property(o => o.TotalAmount).HasColumnName("TOTAL_AMOUNT");
            e.Property(o => o.PaymentMethod).HasColumnName("PAYMENT_METHOD").HasMaxLength(30);
            e.Property(o => o.PaymentStatus).HasColumnName("PAYMENT_STATUS").HasMaxLength(20);
            e.Property(o => o.DeliveryAddressId).HasColumnName("DELIVERY_ADDRESS_ID");
            e.Property(o => o.QrCode).HasColumnName("QR_CODE").HasMaxLength(500);
            e.Property(o => o.Notes).HasColumnName("NOTES").HasMaxLength(500);
            e.Property(o => o.CreatedAt).HasColumnName("CREATED_AT");
            e.Property(o => o.CompletedAt).HasColumnName("COMPLETED_AT");
        });

        // OrderItem
        modelBuilder.Entity<OrderItem>(e =>
        {
            e.Property(oi => oi.OrderItemId).HasColumnName("ORDER_ITEM_ID").ValueGeneratedOnAdd();
            e.Property(oi => oi.OrderId).HasColumnName("ORDER_ID");
            e.Property(oi => oi.ProductId).HasColumnName("PRODUCT_ID");
            e.Property(oi => oi.LotId).HasColumnName("LOT_ID");
            e.Property(oi => oi.Quantity).HasColumnName("QUANTITY");
            e.Property(oi => oi.UnitPrice).HasColumnName("UNIT_PRICE");
            e.Property(oi => oi.ItemDiscount).HasColumnName("ITEM_DISCOUNT");
            e.Property(oi => oi.LineTotal).HasColumnName("LINE_TOTAL");
        });

        // Return
        modelBuilder.Entity<Return>(e =>
        {
            e.Property(r => r.ReturnId).HasColumnName("RETURN_ID").ValueGeneratedOnAdd();
            e.Property(r => r.OrderId).HasColumnName("ORDER_ID");
            e.Property(r => r.OrderItemId).HasColumnName("ORDER_ITEM_ID");
            e.Property(r => r.CustomerId).HasColumnName("CUSTOMER_ID");
            e.Property(r => r.Reason).HasColumnName("REASON").HasMaxLength(500);
            e.Property(r => r.ImageUrls).HasColumnName("IMAGE_URLS").HasMaxLength(2000);
            e.Property(r => r.QuantityReturn).HasColumnName("QUANTITY_RETURN");
            e.Property(r => r.Status).HasColumnName("STATUS").HasMaxLength(20);
            e.Property(r => r.Resolution).HasColumnName("RESOLUTION").HasMaxLength(500);
            e.Property(r => r.RefundAmount).HasColumnName("REFUND_AMOUNT");
            e.Property(r => r.ApprovedBy).HasColumnName("APPROVED_BY");
            e.Property(r => r.CreatedAt).HasColumnName("CREATED_AT");
            e.Property(r => r.ResolvedAt).HasColumnName("RESOLVED_AT");
        });

        // FlashSale
        modelBuilder.Entity<FlashSale>(e =>
        {
            e.Property(f => f.FlashSaleId).HasColumnName("FLASH_SALE_ID").ValueGeneratedOnAdd();
            e.Property(f => f.ProductId).HasColumnName("PRODUCT_ID");
            e.Property(f => f.StoreId).HasColumnName("STORE_ID");
            e.Property(f => f.DiscountPct).HasColumnName("DISCOUNT_PCT");
            e.Property(f => f.StartTime).HasColumnName("START_TIME");
            e.Property(f => f.EndTime).HasColumnName("END_TIME");
            e.Property(f => f.TriggeredBy).HasColumnName("TRIGGERED_BY").HasMaxLength(30);
            e.Property(f => f.LotId).HasColumnName("LOT_ID");
            e.Property(f => f.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1);
        });

        // ===== RELATIONSHIPS =====

        // Category self-reference
        modelBuilder.Entity<Category>()
            .HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product -> Category
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // CustomerAddress -> Customer
        modelBuilder.Entity<CustomerAddress>()
            .HasOne(a => a.Customer)
            .WithMany(c => c.Addresses)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Order -> Customer
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Order -> Store
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Store)
            .WithMany(s => s.Orders)
            .HasForeignKey(o => o.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order -> DeliveryAddress
        modelBuilder.Entity<Order>()
            .HasOne(o => o.DeliveryAddress)
            .WithMany()
            .HasForeignKey(o => o.DeliveryAddressId)
            .OnDelete(DeleteBehavior.SetNull);

        // OrderItem -> Order
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // OrderItem -> Product
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // OrderItem -> ProductLot
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Lot)
            .WithMany()
            .HasForeignKey(oi => oi.LotId)
            .OnDelete(DeleteBehavior.SetNull);

        // Inventory -> Product
        modelBuilder.Entity<Inventory>()
            .HasOne(i => i.Product)
            .WithMany(p => p.Inventories)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Inventory -> Store
        modelBuilder.Entity<Inventory>()
            .HasOne(i => i.Store)
            .WithMany(s => s.Inventories)
            .HasForeignKey(i => i.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // ProductLot -> Product
        modelBuilder.Entity<ProductLot>()
            .HasOne(l => l.Product)
            .WithMany(p => p.ProductLots)
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // ProductLot -> Store
        modelBuilder.Entity<ProductLot>()
            .HasOne(l => l.Store)
            .WithMany()
            .HasForeignKey(l => l.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // FlashSale -> Product
        modelBuilder.Entity<FlashSale>()
            .HasOne(f => f.Product)
            .WithMany(p => p.FlashSales)
            .HasForeignKey(f => f.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // FlashSale -> Store
        modelBuilder.Entity<FlashSale>()
            .HasOne(f => f.Store)
            .WithMany()
            .HasForeignKey(f => f.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        // FlashSale -> ProductLot
        modelBuilder.Entity<FlashSale>()
            .HasOne(f => f.Lot)
            .WithMany()
            .HasForeignKey(f => f.LotId)
            .OnDelete(DeleteBehavior.SetNull);

        // Staff -> Store
        modelBuilder.Entity<Staff>()
            .HasOne(s => s.Store)
            .WithMany(st => st.StaffMembers)
            .HasForeignKey(s => s.StoreId)
            .OnDelete(DeleteBehavior.SetNull);

        // Return -> Order
        modelBuilder.Entity<Return>()
            .HasOne(r => r.Order)
            .WithMany()
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Return -> OrderItem
        modelBuilder.Entity<Return>()
            .HasOne(r => r.OrderItem)
            .WithMany()
            .HasForeignKey(r => r.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Return -> Customer
        modelBuilder.Entity<Return>()
            .HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Return -> Staff (ApprovedBy)
        modelBuilder.Entity<Return>()
            .HasOne(r => r.ApprovedByStaff)
            .WithMany()
            .HasForeignKey(r => r.ApprovedBy)
            .OnDelete(DeleteBehavior.SetNull);

        // ProductReview -> Product
        modelBuilder.Entity<ProductReview>()
            .HasOne<Product>()
            .WithMany()
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== NEW ENTITY COLUMN MAPPINGS =====

        // RefreshToken
        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.Property(r => r.RefreshTokenId).HasColumnName("REFRESH_TOKEN_ID").ValueGeneratedOnAdd();
            e.Property(r => r.Token).HasColumnName("TOKEN").HasMaxLength(500);
            e.Property(r => r.UserType).HasColumnName("USER_TYPE").HasMaxLength(20);
            e.Property(r => r.UserId).HasColumnName("USER_ID");
            e.Property(r => r.ExpiresAt).HasColumnName("EXPIRES_AT");
            e.Property(r => r.CreatedAt).HasColumnName("CREATED_AT");
            e.Property(r => r.RevokedAt).HasColumnName("REVOKED_AT");
            e.Property(r => r.ReplacedByToken).HasColumnName("REPLACED_BY_TOKEN").HasMaxLength(500);
        });

        // Coupon
        modelBuilder.Entity<Coupon>(e =>
        {
            e.Property(c => c.CouponId).HasColumnName("COUPON_ID").ValueGeneratedOnAdd();
            e.Property(c => c.Code).HasColumnName("CODE").HasMaxLength(50);
            e.Property(c => c.Description).HasColumnName("DESCRIPTION").HasMaxLength(500);
            e.Property(c => c.DiscountType).HasColumnName("DISCOUNT_TYPE").HasMaxLength(20);
            e.Property(c => c.DiscountValue).HasColumnName("DISCOUNT_VALUE");
            e.Property(c => c.MinOrderAmount).HasColumnName("MIN_ORDER_AMOUNT");
            e.Property(c => c.MaxDiscountAmount).HasColumnName("MAX_DISCOUNT_AMOUNT");
            e.Property(c => c.MaxUsage).HasColumnName("MAX_USAGE");
            e.Property(c => c.CurrentUsage).HasColumnName("CURRENT_USAGE");
            e.Property(c => c.MaxUsagePerCustomer).HasColumnName("MAX_USAGE_PER_CUSTOMER");
            e.Property(c => c.CategoryId).HasColumnName("CATEGORY_ID");
            e.Property(c => c.ProductId).HasColumnName("PRODUCT_ID");
            e.Property(c => c.StartDate).HasColumnName("START_DATE");
            e.Property(c => c.EndDate).HasColumnName("END_DATE");
            e.Property(c => c.IsActive).HasColumnName("IS_ACTIVE").HasMaxLength(1);
            e.Property(c => c.CreatedAt).HasColumnName("CREATED_AT");
        });

        // CouponUsage
        modelBuilder.Entity<CouponUsage>(e =>
        {
            e.Property(u => u.CouponUsageId).HasColumnName("COUPON_USAGE_ID").ValueGeneratedOnAdd();
            e.Property(u => u.CouponId).HasColumnName("COUPON_ID");
            e.Property(u => u.CustomerId).HasColumnName("CUSTOMER_ID");
            e.Property(u => u.OrderId).HasColumnName("ORDER_ID");
            e.Property(u => u.DiscountApplied).HasColumnName("DISCOUNT_APPLIED");
            e.Property(u => u.UsedAt).HasColumnName("USED_AT");
        });

        // Wishlist
        modelBuilder.Entity<Wishlist>(e =>
        {
            e.Property(w => w.WishlistId).HasColumnName("WISHLIST_ID").ValueGeneratedOnAdd();
            e.Property(w => w.CustomerId).HasColumnName("CUSTOMER_ID");
            e.Property(w => w.ProductId).HasColumnName("PRODUCT_ID");
            e.Property(w => w.CreatedAt).HasColumnName("CREATED_AT");
        });

        // Notification
        modelBuilder.Entity<Notification>(e =>
        {
            e.Property(n => n.NotificationId).HasColumnName("NOTIFICATION_ID").ValueGeneratedOnAdd();
            e.Property(n => n.UserType).HasColumnName("USER_TYPE").HasMaxLength(20);
            e.Property(n => n.UserId).HasColumnName("USER_ID");
            e.Property(n => n.Title).HasColumnName("TITLE").HasMaxLength(200);
            e.Property(n => n.Message).HasColumnName("MESSAGE").HasMaxLength(1000);
            e.Property(n => n.Type).HasColumnName("TYPE").HasMaxLength(30);
            e.Property(n => n.ReferenceType).HasColumnName("REFERENCE_TYPE").HasMaxLength(30);
            e.Property(n => n.ReferenceId).HasColumnName("REFERENCE_ID");
            e.Property(n => n.IsRead).HasColumnName("IS_READ").HasMaxLength(1);
            e.Property(n => n.CreatedAt).HasColumnName("CREATED_AT");
            e.Property(n => n.ReadAt).HasColumnName("READ_AT");
        });

        // AuditLog
        modelBuilder.Entity<AuditLog>(e =>
        {
            e.Property(a => a.AuditLogId).HasColumnName("AUDIT_LOG_ID").ValueGeneratedOnAdd();
            e.Property(a => a.UserType).HasColumnName("USER_TYPE").HasMaxLength(20);
            e.Property(a => a.UserId).HasColumnName("USER_ID");
            e.Property(a => a.UserName).HasColumnName("USER_NAME").HasMaxLength(200);
            e.Property(a => a.Action).HasColumnName("ACTION").HasMaxLength(50);
            e.Property(a => a.EntityType).HasColumnName("ENTITY_TYPE").HasMaxLength(50);
            e.Property(a => a.EntityId).HasColumnName("ENTITY_ID");
            e.Property(a => a.OldValues).HasColumnName("OLD_VALUES").HasMaxLength(4000);
            e.Property(a => a.NewValues).HasColumnName("NEW_VALUES").HasMaxLength(4000);
            e.Property(a => a.IpAddress).HasColumnName("IP_ADDRESS").HasMaxLength(50);
            e.Property(a => a.CreatedAt).HasColumnName("CREATED_AT");
        });

        // ===== NEW ENTITY RELATIONSHIPS =====

        // Coupon -> Category
        modelBuilder.Entity<Coupon>()
            .HasOne(c => c.Category)
            .WithMany()
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        // Coupon -> Product
        modelBuilder.Entity<Coupon>()
            .HasOne(c => c.Product)
            .WithMany()
            .HasForeignKey(c => c.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        // CouponUsage -> Coupon
        modelBuilder.Entity<CouponUsage>()
            .HasOne(u => u.Coupon)
            .WithMany(c => c.Usages)
            .HasForeignKey(u => u.CouponId)
            .OnDelete(DeleteBehavior.Restrict);

        // CouponUsage -> Customer
        modelBuilder.Entity<CouponUsage>()
            .HasOne(u => u.Customer)
            .WithMany()
            .HasForeignKey(u => u.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // CouponUsage -> Order
        modelBuilder.Entity<CouponUsage>()
            .HasOne(u => u.Order)
            .WithMany()
            .HasForeignKey(u => u.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Wishlist -> Customer
        modelBuilder.Entity<Wishlist>()
            .HasOne(w => w.Customer)
            .WithMany()
            .HasForeignKey(w => w.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Wishlist -> Product
        modelBuilder.Entity<Wishlist>()
            .HasOne(w => w.Product)
            .WithMany()
            .HasForeignKey(w => w.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique constraint: Customer+Product in Wishlist
        modelBuilder.Entity<Wishlist>()
            .HasIndex(w => new { w.CustomerId, w.ProductId })
            .IsUnique();

        // ===== SEED DATA (Tiếng Việt có dấu) =====

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, Name = "Nước giải khát", IsPerishable = 'N', AllowReturn = 'Y' },
            new Category { CategoryId = 2, Name = "Bánh kẹo", IsPerishable = 'N', AllowReturn = 'Y' },
            new Category { CategoryId = 3, Name = "Mì - Cháo - Phở", IsPerishable = 'N', AllowReturn = 'Y' },
            new Category { CategoryId = 4, Name = "Sữa - Sữa chua", IsPerishable = 'Y', AllowReturn = 'N' },
            new Category { CategoryId = 5, Name = "Đồ ăn nhanh", IsPerishable = 'Y', AllowReturn = 'N' },
            new Category { CategoryId = 6, Name = "Đồ dùng cá nhân", IsPerishable = 'N', AllowReturn = 'Y' },
            new Category { CategoryId = 7, Name = "Văn phòng phẩm", IsPerishable = 'N', AllowReturn = 'Y' },
            new Category { CategoryId = 8, Name = "Đồ uống có cồn", IsPerishable = 'N', AllowReturn = 'Y' }
        );

        // Seed Products
        modelBuilder.Entity<Product>().HasData(
            // Nước giải khát (CategoryId = 1)
            new Product { ProductId = 1, Sku = "NGK-001", Name = "Coca Cola lon 330ml", CategoryId = 1, UnitPrice = 12000, CostPrice = 8500, Unit = "Lon", Description = "Nước ngọt Coca Cola lon 330ml", IsActive = 'Y' },
            new Product { ProductId = 2, Sku = "NGK-002", Name = "Pepsi lon 330ml", CategoryId = 1, UnitPrice = 11000, CostPrice = 8000, Unit = "Lon", Description = "Nước ngọt Pepsi lon 330ml", IsActive = 'Y' },
            new Product { ProductId = 3, Sku = "NGK-003", Name = "7Up lon 330ml", CategoryId = 1, UnitPrice = 11000, CostPrice = 8000, Unit = "Lon", Description = "Nước ngọt 7Up lon 330ml", IsActive = 'Y' },
            new Product { ProductId = 4, Sku = "NGK-004", Name = "Nước suối Aquafina 500ml", CategoryId = 1, UnitPrice = 6000, CostPrice = 3500, Unit = "Chai", Description = "Nước tinh khiết Aquafina 500ml", IsActive = 'Y' },
            new Product { ProductId = 5, Sku = "NGK-005", Name = "Trà xanh 0 độ 500ml", CategoryId = 1, UnitPrice = 10000, CostPrice = 7000, Unit = "Chai", Description = "Trà xanh không độ 500ml", IsActive = 'Y' },
            new Product { ProductId = 6, Sku = "NGK-006", Name = "Red Bull 250ml", CategoryId = 1, UnitPrice = 15000, CostPrice = 11000, Unit = "Lon", Description = "Nước tăng lực Red Bull 250ml", IsActive = 'Y' },
            new Product { ProductId = 7, Sku = "NGK-007", Name = "Sting dâu 330ml", CategoryId = 1, UnitPrice = 10000, CostPrice = 7000, Unit = "Chai", Description = "Nước tăng lực Sting vị dâu", IsActive = 'Y' },
            new Product { ProductId = 8, Sku = "NGK-008", Name = "C2 chanh 455ml", CategoryId = 1, UnitPrice = 10000, CostPrice = 7000, Unit = "Chai", Description = "Trà C2 vị chanh 455ml", IsActive = 'Y' },

            // Bánh kẹo (CategoryId = 2)
            new Product { ProductId = 9, Sku = "BK-001", Name = "Bánh Oreo 133g", CategoryId = 2, UnitPrice = 22000, CostPrice = 16000, Unit = "Gói", Description = "Bánh quy Oreo socola 133g", IsActive = 'Y' },
            new Product { ProductId = 10, Sku = "BK-002", Name = "Snack Lay's 95g", CategoryId = 2, UnitPrice = 18000, CostPrice = 13000, Unit = "Gói", Description = "Snack khoai tây Lay's 95g", IsActive = 'Y' },
            new Product { ProductId = 11, Sku = "BK-003", Name = "Kẹo Mentos 37g", CategoryId = 2, UnitPrice = 8000, CostPrice = 5500, Unit = "Thỏi", Description = "Kẹo Mentos bạc hà 37g", IsActive = 'Y' },
            new Product { ProductId = 12, Sku = "BK-004", Name = "Socola KitKat 2F", CategoryId = 2, UnitPrice = 12000, CostPrice = 8500, Unit = "Thanh", Description = "Socola KitKat 2 ngón", IsActive = 'Y' },
            new Product { ProductId = 13, Sku = "BK-005", Name = "Bánh Chocopie 6 cái", CategoryId = 2, UnitPrice = 28000, CostPrice = 20000, Unit = "Hộp", Description = "Bánh Chocopie hộp 6 cái", IsActive = 'Y' },
            new Product { ProductId = 14, Sku = "BK-006", Name = "Snack Oishi tôm 40g", CategoryId = 2, UnitPrice = 7000, CostPrice = 4500, Unit = "Gói", Description = "Snack Oishi vị tôm 40g", IsActive = 'Y' },

            // Mì - Cháo - Phở (CategoryId = 3)
            new Product { ProductId = 15, Sku = "MI-001", Name = "Mì Hảo Hảo tôm chua cay", CategoryId = 3, UnitPrice = 5000, CostPrice = 3500, Unit = "Gói", Description = "Mì Hảo Hảo tôm chua cay 75g", IsActive = 'Y' },
            new Product { ProductId = 16, Sku = "MI-002", Name = "Mì 3 Miền tôm chua cay", CategoryId = 3, UnitPrice = 5000, CostPrice = 3500, Unit = "Gói", Description = "Mì 3 Miền tôm chua cay", IsActive = 'Y' },
            new Product { ProductId = 17, Sku = "MI-003", Name = "Phở bò Vifon", CategoryId = 3, UnitPrice = 8000, CostPrice = 5500, Unit = "Gói", Description = "Phở bò Vifon 65g", IsActive = 'Y' },
            new Product { ProductId = 18, Sku = "MI-004", Name = "Mì Omachi xốt bò hầm", CategoryId = 3, UnitPrice = 7000, CostPrice = 5000, Unit = "Gói", Description = "Mì Omachi xốt bò hầm 80g", IsActive = 'Y' },
            new Product { ProductId = 19, Sku = "MI-005", Name = "Cháo Cây Thị gà", CategoryId = 3, UnitPrice = 12000, CostPrice = 8500, Unit = "Gói", Description = "Cháo Cây Thị vị gà 50g", IsActive = 'Y' },

            // Sữa - Sữa chua (CategoryId = 4)
            new Product { ProductId = 20, Sku = "SUA-001", Name = "Sữa tươi TH True Milk 180ml", CategoryId = 4, UnitPrice = 8000, CostPrice = 6000, Unit = "Hộp", Description = "Sữa tươi tiệt trùng TH 180ml", IsActive = 'Y' },
            new Product { ProductId = 21, Sku = "SUA-002", Name = "Sữa đậu nành Fami 200ml", CategoryId = 4, UnitPrice = 7000, CostPrice = 5000, Unit = "Hộp", Description = "Sữa đậu nành Fami 200ml", IsActive = 'Y' },
            new Product { ProductId = 22, Sku = "SUA-003", Name = "Sữa chua Vinamilk 100g", CategoryId = 4, UnitPrice = 6000, CostPrice = 4000, Unit = "Hộp", Description = "Sữa chua Vinamilk có đường", IsActive = 'Y' },
            new Product { ProductId = 23, Sku = "SUA-004", Name = "Sữa Milo 180ml", CategoryId = 4, UnitPrice = 8000, CostPrice = 6000, Unit = "Hộp", Description = "Sữa lúa mạch Milo 180ml", IsActive = 'Y' },
            new Product { ProductId = 24, Sku = "SUA-005", Name = "Yakult 5 chai", CategoryId = 4, UnitPrice = 22000, CostPrice = 16000, Unit = "Lốc", Description = "Sữa lên men Yakult lốc 5 chai", IsActive = 'Y' },

            // Đồ ăn nhanh (CategoryId = 5)
            new Product { ProductId = 25, Sku = "DAN-001", Name = "Xúc xích CP 40g", CategoryId = 5, UnitPrice = 8000, CostPrice = 5500, Unit = "Cây", Description = "Xúc xích CP 40g", IsActive = 'Y' },
            new Product { ProductId = 26, Sku = "DAN-002", Name = "Bánh mì que phô mai", CategoryId = 5, UnitPrice = 15000, CostPrice = 10000, Unit = "Cái", Description = "Bánh mì que nhân phô mai", IsActive = 'Y' },
            new Product { ProductId = 27, Sku = "DAN-003", Name = "Cơm cuộn rong biển", CategoryId = 5, UnitPrice = 25000, CostPrice = 18000, Unit = "Hộp", Description = "Cơm cuộn rong biển HTT", IsActive = 'Y' },
            new Product { ProductId = 28, Sku = "DAN-004", Name = "Sandwich trứng", CategoryId = 5, UnitPrice = 20000, CostPrice = 14000, Unit = "Cái", Description = "Sandwich trứng HTT", IsActive = 'Y' },
            new Product { ProductId = 29, Sku = "DAN-005", Name = "Tokbokki Hàn Quốc", CategoryId = 5, UnitPrice = 35000, CostPrice = 25000, Unit = "Hộp", Description = "Tokbokki sốt cay Hàn Quốc", IsActive = 'Y' },
            new Product { ProductId = 30, Sku = "DAN-006", Name = "Gà rán 1 miếng", CategoryId = 5, UnitPrice = 29000, CostPrice = 20000, Unit = "Cái", Description = "Gà rán giòn 1 miếng", IsActive = 'Y' },

            // Đồ dùng cá nhân (CategoryId = 6)
            new Product { ProductId = 31, Sku = "CN-001", Name = "Kem đánh răng PS 100g", CategoryId = 6, UnitPrice = 18000, CostPrice = 13000, Unit = "Tuýp", Description = "Kem đánh răng PS bạc hà 100g", IsActive = 'Y' },
            new Product { ProductId = 32, Sku = "CN-002", Name = "Dầu gội Clear 140ml", CategoryId = 6, UnitPrice = 35000, CostPrice = 25000, Unit = "Chai", Description = "Dầu gội Clear mát lạnh 140ml", IsActive = 'Y' },
            new Product { ProductId = 33, Sku = "CN-003", Name = "Sữa tắm Lifebuoy 250ml", CategoryId = 6, UnitPrice = 42000, CostPrice = 30000, Unit = "Chai", Description = "Sữa tắm Lifebuoy 250ml", IsActive = 'Y' },
            new Product { ProductId = 34, Sku = "CN-004", Name = "Khăn giấy Pulppy 100 tờ", CategoryId = 6, UnitPrice = 15000, CostPrice = 10000, Unit = "Gói", Description = "Khăn giấy Pulppy 100 tờ", IsActive = 'Y' },
            new Product { ProductId = 35, Sku = "CN-005", Name = "Bàn chải Colgate", CategoryId = 6, UnitPrice = 12000, CostPrice = 8000, Unit = "Cái", Description = "Bàn chải Colgate Slim Soft", IsActive = 'Y' },

            // Văn phòng phẩm (CategoryId = 7)
            new Product { ProductId = 36, Sku = "VP-001", Name = "Bút bi Thiên Long TL-027", CategoryId = 7, UnitPrice = 5000, CostPrice = 3000, Unit = "Cây", Description = "Bút bi Thiên Long xanh", IsActive = 'Y' },
            new Product { ProductId = 37, Sku = "VP-002", Name = "Vở 96 trang", CategoryId = 7, UnitPrice = 8000, CostPrice = 5500, Unit = "Cuốn", Description = "Vở 96 trang kẻ ngang", IsActive = 'Y' },
            new Product { ProductId = 38, Sku = "VP-003", Name = "Keo dán UHU 8ml", CategoryId = 7, UnitPrice = 10000, CostPrice = 7000, Unit = "Tuýp", Description = "Keo dán UHU 8ml", IsActive = 'Y' },
            new Product { ProductId = 39, Sku = "VP-004", Name = "Bút chì 2B", CategoryId = 7, UnitPrice = 3000, CostPrice = 1800, Unit = "Cây", Description = "Bút chì 2B Thiên Long", IsActive = 'Y' },
            new Product { ProductId = 40, Sku = "VP-005", Name = "Tẩy 2B", CategoryId = 7, UnitPrice = 3000, CostPrice = 1800, Unit = "Cái", Description = "Tẩy 2B Thiên Long", IsActive = 'Y' },

            // Đồ uống có cồn (CategoryId = 8)
            new Product { ProductId = 41, Sku = "BIA-001", Name = "Bia Tiger lon 330ml", CategoryId = 8, UnitPrice = 15000, CostPrice = 11000, Unit = "Lon", Description = "Bia Tiger lon 330ml", IsActive = 'Y' },
            new Product { ProductId = 42, Sku = "BIA-002", Name = "Bia Heineken lon 330ml", CategoryId = 8, UnitPrice = 18000, CostPrice = 13000, Unit = "Lon", Description = "Bia Heineken lon 330ml", IsActive = 'Y' },
            new Product { ProductId = 43, Sku = "BIA-003", Name = "Bia Sài Gòn Special 330ml", CategoryId = 8, UnitPrice = 14000, CostPrice = 10000, Unit = "Lon", Description = "Bia Sài Gòn Special lon 330ml", IsActive = 'Y' },
            new Product { ProductId = 44, Sku = "BIA-004", Name = "Bia 333 lon 330ml", CategoryId = 8, UnitPrice = 12000, CostPrice = 8500, Unit = "Lon", Description = "Bia 333 lon 330ml", IsActive = 'Y' },
            new Product { ProductId = 45, Sku = "BIA-005", Name = "Rượu vang Chile 750ml", CategoryId = 8, UnitPrice = 250000, CostPrice = 180000, Unit = "Chai", Description = "Rượu vang đỏ Chile 750ml", IsActive = 'Y' }
        );

        // Seed Stores
        modelBuilder.Entity<Store>().HasData(
            new Store { StoreId = 1, Name = "HTT Nguyễn Huệ", Address = "123 Nguyễn Huệ, Quận 1, TP.HCM", Phone = "028-1234-5678", OpenTime = "06:00", CloseTime = "23:00", IsActive = 'Y', Lat = 10.7731m, Lng = 106.7030m },
            new Store { StoreId = 2, Name = "HTT Lê Lợi", Address = "456 Lê Lợi, Quận 1, TP.HCM", Phone = "028-8765-4321", OpenTime = "06:00", CloseTime = "23:00", IsActive = 'Y', Lat = 10.7726m, Lng = 106.6980m },
            new Store { StoreId = 3, Name = "HTT Phạm Văn Đồng", Address = "789 Phạm Văn Đồng, Thủ Đức, TP.HCM", Phone = "028-1111-2222", OpenTime = "00:00", CloseTime = "23:59", IsActive = 'Y', Lat = 10.8380m, Lng = 106.6830m }
        );

        // Seed Inventory (mỗi sản phẩm tồn kho tại cả 3 store)
        var inventoryList = new List<object>();
        int invId = 1;
        for (int storeId = 1; storeId <= 3; storeId++)
        {
            for (int productId = 1; productId <= 45; productId++)
            {
                int qty = storeId == 1 ? 100 : (storeId == 2 ? 80 : 60);
                inventoryList.Add(new
                {
                    InventoryId = invId++,
                    ProductId = productId,
                    StoreId = storeId,
                    Quantity = (decimal)qty,
                    LowStockThreshold = 10m,
                    LastUpdated = new DateTime(2026, 3, 30, 0, 0, 0, DateTimeKind.Utc)
                });
            }
        }
        modelBuilder.Entity<Inventory>().HasData(inventoryList.ToArray());

        // Seed ProductLots (lô hàng cho sản phẩm dễ hư hỏng)
        modelBuilder.Entity<ProductLot>().HasData(
            new ProductLot { LotId = 1, ProductId = 20, StoreId = 1, LotNumber = "LOT-SUA-001", MfgDate = new DateTime(2026, 3, 1), ExpDate = new DateTime(2026, 4, 15), Quantity = 50, RemainingQty = 45, ImportDate = new DateTime(2026, 3, 5) },
            new ProductLot { LotId = 2, ProductId = 20, StoreId = 1, LotNumber = "LOT-SUA-002", MfgDate = new DateTime(2026, 3, 15), ExpDate = new DateTime(2026, 4, 30), Quantity = 50, RemainingQty = 50, ImportDate = new DateTime(2026, 3, 18) },
            new ProductLot { LotId = 3, ProductId = 22, StoreId = 1, LotNumber = "LOT-SC-001", MfgDate = new DateTime(2026, 3, 10), ExpDate = new DateTime(2026, 4, 10), Quantity = 60, RemainingQty = 55, ImportDate = new DateTime(2026, 3, 12) },
            new ProductLot { LotId = 4, ProductId = 24, StoreId = 1, LotNumber = "LOT-YAK-001", MfgDate = new DateTime(2026, 3, 20), ExpDate = new DateTime(2026, 4, 20), Quantity = 40, RemainingQty = 40, ImportDate = new DateTime(2026, 3, 22) },
            new ProductLot { LotId = 5, ProductId = 25, StoreId = 1, LotNumber = "LOT-XX-001", MfgDate = new DateTime(2026, 3, 5), ExpDate = new DateTime(2026, 4, 5), Quantity = 80, RemainingQty = 60, ImportDate = new DateTime(2026, 3, 7) },
            new ProductLot { LotId = 6, ProductId = 28, StoreId = 1, LotNumber = "LOT-SW-001", MfgDate = new DateTime(2026, 3, 29), ExpDate = new DateTime(2026, 4, 1), Quantity = 20, RemainingQty = 18, ImportDate = new DateTime(2026, 3, 29) },
            new ProductLot { LotId = 7, ProductId = 27, StoreId = 1, LotNumber = "LOT-CC-001", MfgDate = new DateTime(2026, 3, 28), ExpDate = new DateTime(2026, 3, 31), Quantity = 15, RemainingQty = 10, ImportDate = new DateTime(2026, 3, 28) },
            new ProductLot { LotId = 8, ProductId = 23, StoreId = 2, LotNumber = "LOT-MILO-001", MfgDate = new DateTime(2026, 3, 1), ExpDate = new DateTime(2026, 5, 1), Quantity = 40, RemainingQty = 35, ImportDate = new DateTime(2026, 3, 3) }
        );

        // Seed Customers
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, FullName = "Nguyễn Văn An", Phone = "0901111111", Email = "an.nguyen@gmail.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), LoyaltyPoints = 150, CreatedAt = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc), IsActive = 'Y' },
            new Customer { CustomerId = 2, FullName = "Trần Thị Bình", Phone = "0902222222", Email = "binh.tran@gmail.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), LoyaltyPoints = 320, CreatedAt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = 'Y' },
            new Customer { CustomerId = 3, FullName = "Lê Hoàng Cường", Phone = "0903333333", Email = "cuong.le@gmail.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), LoyaltyPoints = 80, CreatedAt = new DateTime(2026, 2, 20, 0, 0, 0, DateTimeKind.Utc), IsActive = 'Y' },
            new Customer { CustomerId = 4, FullName = "Phạm Minh Dũng", Phone = "0904444444", Email = "dung.pham@gmail.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), LoyaltyPoints = 500, CreatedAt = new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc), IsActive = 'Y' },
            new Customer { CustomerId = 5, FullName = "Hoàng Thị Em", Phone = "0905555555", Email = "em.hoang@gmail.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"), LoyaltyPoints = 0, CreatedAt = new DateTime(2026, 3, 25, 0, 0, 0, DateTimeKind.Utc), IsActive = 'Y' }
        );

        // Seed CustomerAddresses
        modelBuilder.Entity<CustomerAddress>().HasData(
            new CustomerAddress { AddressId = 1, CustomerId = 1, Label = "Nhà", Street = "45 Nguyễn Trãi", District = "Quận 1", City = "TP.HCM", Lat = 10.7720m, Lng = 106.6980m, IsDefault = 'Y' },
            new CustomerAddress { AddressId = 2, CustomerId = 1, Label = "Công ty", Street = "100 Lê Lợi", District = "Quận 1", City = "TP.HCM", Lat = 10.7730m, Lng = 106.7000m, IsDefault = 'N' },
            new CustomerAddress { AddressId = 3, CustomerId = 2, Label = "Nhà", Street = "78 Trần Hưng Đạo", District = "Quận 5", City = "TP.HCM", Lat = 10.7540m, Lng = 106.6780m, IsDefault = 'Y' },
            new CustomerAddress { AddressId = 4, CustomerId = 3, Label = "Nhà", Street = "200 Phạm Văn Đồng", District = "Thủ Đức", City = "TP.HCM", Lat = 10.8350m, Lng = 106.6800m, IsDefault = 'Y' },
            new CustomerAddress { AddressId = 5, CustomerId = 4, Label = "Nhà", Street = "55 Võ Văn Tần", District = "Quận 3", City = "TP.HCM", Lat = 10.7780m, Lng = 106.6900m, IsDefault = 'Y' },
            new CustomerAddress { AddressId = 6, CustomerId = 5, Label = "Nhà", Street = "12 Nguyễn Huệ", District = "Quận 1", City = "TP.HCM", Lat = 10.7735m, Lng = 106.7035m, IsDefault = 'Y' }
        );

        // Seed Staff
        modelBuilder.Entity<Staff>().HasData(
            new Staff { StaffId = 1, FullName = "Quản trị viên HTT", Phone = "0900000000", Email = "admin@gmail.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = "ADMIN", StoreId = 1, IsActive = 'Y' },
            new Staff { StaffId = 2, FullName = "Nguyễn Thị Hoa", Phone = "0911111111", Email = "hoa.nguyen@htt.vn", PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"), Role = "MANAGER", StoreId = 1, IsActive = 'Y' },
            new Staff { StaffId = 3, FullName = "Trần Văn Bảo", Phone = "0922222222", Email = "bao.tran@htt.vn", PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"), Role = "CASHIER", StoreId = 1, IsActive = 'Y' },
            new Staff { StaffId = 4, FullName = "Lê Thị Cẩm", Phone = "0933333333", Email = "cam.le@htt.vn", PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"), Role = "PICKER", StoreId = 1, IsActive = 'Y' },
            new Staff { StaffId = 5, FullName = "Phạm Văn Đạt", Phone = "0944444444", Email = "dat.pham@htt.vn", PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"), Role = "MANAGER", StoreId = 2, IsActive = 'Y' },
            new Staff { StaffId = 6, FullName = "Hoàng Thị Giang", Phone = "0955555555", Email = "giang.hoang@htt.vn", PasswordHash = BCrypt.Net.BCrypt.HashPassword("staff123"), Role = "CASHIER", StoreId = 3, IsActive = 'Y' }
        );

        // Seed Orders
        modelBuilder.Entity<Order>().HasData(
            // Đơn 1: Nguyễn Văn An - mua tại cửa hàng
            new Order { OrderId = 1, CustomerId = 1, StoreId = 1, OrderType = "IN_STORE", Status = "COMPLETED", Subtotal = 46000, ShippingFee = 0, DiscountAmount = 0, TotalAmount = 46000, PaymentMethod = "CASH", PaymentStatus = "PAID", Notes = "Khách quen", CreatedAt = new DateTime(2026, 3, 25, 10, 30, 0, DateTimeKind.Utc), CompletedAt = new DateTime(2026, 3, 25, 10, 35, 0, DateTimeKind.Utc) },
            // Đơn 2: Trần Thị Bình - đặt giao hàng
            new Order { OrderId = 2, CustomerId = 2, StoreId = 1, OrderType = "DELIVERY", Status = "COMPLETED", Subtotal = 75000, ShippingFee = 15000, DiscountAmount = 5000, TotalAmount = 85000, PaymentMethod = "MOMO", PaymentStatus = "PAID", DeliveryAddressId = 3, Notes = "Giao trước 12h", CreatedAt = new DateTime(2026, 3, 26, 9, 0, 0, DateTimeKind.Utc), CompletedAt = new DateTime(2026, 3, 26, 10, 15, 0, DateTimeKind.Utc) },
            // Đơn 3: Lê Hoàng Cường - mua tại cửa hàng
            new Order { OrderId = 3, CustomerId = 3, StoreId = 3, OrderType = "IN_STORE", Status = "COMPLETED", Subtotal = 35000, ShippingFee = 0, DiscountAmount = 0, TotalAmount = 35000, PaymentMethod = "CASH", PaymentStatus = "PAID", CreatedAt = new DateTime(2026, 3, 27, 14, 0, 0, DateTimeKind.Utc), CompletedAt = new DateTime(2026, 3, 27, 14, 5, 0, DateTimeKind.Utc) },
            // Đơn 4: Phạm Minh Dũng - đặt giao hàng
            new Order { OrderId = 4, CustomerId = 4, StoreId = 2, OrderType = "DELIVERY", Status = "COMPLETED", Subtotal = 320000, ShippingFee = 0, DiscountAmount = 20000, TotalAmount = 300000, PaymentMethod = "BANK_TRANSFER", PaymentStatus = "PAID", DeliveryAddressId = 5, Notes = "VIP - miễn phí ship", CreatedAt = new DateTime(2026, 3, 28, 18, 0, 0, DateTimeKind.Utc), CompletedAt = new DateTime(2026, 3, 28, 19, 0, 0, DateTimeKind.Utc) },
            // Đơn 5: Hoàng Thị Em - đang xử lý
            new Order { OrderId = 5, CustomerId = 5, StoreId = 1, OrderType = "DELIVERY", Status = "PROCESSING", Subtotal = 55000, ShippingFee = 15000, DiscountAmount = 0, TotalAmount = 70000, PaymentMethod = "COD", PaymentStatus = "PENDING", DeliveryAddressId = 6, CreatedAt = new DateTime(2026, 3, 30, 8, 0, 0, DateTimeKind.Utc) },
            // Đơn 6: Nguyễn Văn An - đơn mới
            new Order { OrderId = 6, CustomerId = 1, StoreId = 1, OrderType = "IN_STORE", Status = "COMPLETED", Subtotal = 24000, ShippingFee = 0, DiscountAmount = 0, TotalAmount = 24000, PaymentMethod = "CASH", PaymentStatus = "PAID", CreatedAt = new DateTime(2026, 3, 29, 16, 0, 0, DateTimeKind.Utc), CompletedAt = new DateTime(2026, 3, 29, 16, 5, 0, DateTimeKind.Utc) },
            // Đơn 7: Trần Thị Bình - đã hủy
            new Order { OrderId = 7, CustomerId = 2, StoreId = 1, OrderType = "DELIVERY", Status = "CANCELLED", Subtotal = 42000, ShippingFee = 15000, DiscountAmount = 0, TotalAmount = 57000, PaymentMethod = "MOMO", PaymentStatus = "REFUNDED", DeliveryAddressId = 3, Notes = "Khách hủy đơn", CreatedAt = new DateTime(2026, 3, 29, 11, 0, 0, DateTimeKind.Utc) },
            // Đơn 8: Phạm Minh Dũng - mua tại cửa hàng
            new Order { OrderId = 8, CustomerId = 4, StoreId = 1, OrderType = "IN_STORE", Status = "COMPLETED", Subtotal = 150000, ShippingFee = 0, DiscountAmount = 10000, TotalAmount = 140000, PaymentMethod = "BANK_TRANSFER", PaymentStatus = "PAID", CreatedAt = new DateTime(2026, 3, 30, 12, 0, 0, DateTimeKind.Utc), CompletedAt = new DateTime(2026, 3, 30, 12, 10, 0, DateTimeKind.Utc) }
        );

        // Seed OrderItems
        modelBuilder.Entity<OrderItem>().HasData(
            // Đơn 1: Coca + Mì Hảo Hảo x3 + Snack Lay's
            new OrderItem { OrderItemId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 12000, ItemDiscount = 0, LineTotal = 24000 },
            new OrderItem { OrderItemId = 2, OrderId = 1, ProductId = 15, Quantity = 2, UnitPrice = 5000, ItemDiscount = 0, LineTotal = 10000 },
            new OrderItem { OrderItemId = 3, OrderId = 1, ProductId = 12, Quantity = 1, UnitPrice = 12000, ItemDiscount = 0, LineTotal = 12000 },

            // Đơn 2: Sữa TH x2 + Bánh Chocopie + Tokbokki
            new OrderItem { OrderItemId = 4, OrderId = 2, ProductId = 20, LotId = 1, Quantity = 2, UnitPrice = 8000, ItemDiscount = 0, LineTotal = 16000 },
            new OrderItem { OrderItemId = 5, OrderId = 2, ProductId = 13, Quantity = 1, UnitPrice = 28000, ItemDiscount = 0, LineTotal = 28000 },
            new OrderItem { OrderItemId = 6, OrderId = 2, ProductId = 29, Quantity = 1, UnitPrice = 35000, ItemDiscount = 4000, LineTotal = 31000 },

            // Đơn 3: Bia Tiger x2 + Snack Oishi
            new OrderItem { OrderItemId = 7, OrderId = 3, ProductId = 41, Quantity = 2, UnitPrice = 15000, ItemDiscount = 0, LineTotal = 30000 },
            new OrderItem { OrderItemId = 8, OrderId = 3, ProductId = 14, Quantity = 1, UnitPrice = 7000, ItemDiscount = 2000, LineTotal = 5000 },

            // Đơn 4: Rượu vang + Bia Heineken x2 + Snack Lay's x2
            new OrderItem { OrderItemId = 9, OrderId = 4, ProductId = 45, Quantity = 1, UnitPrice = 250000, ItemDiscount = 0, LineTotal = 250000 },
            new OrderItem { OrderItemId = 10, OrderId = 4, ProductId = 42, Quantity = 2, UnitPrice = 18000, ItemDiscount = 0, LineTotal = 36000 },
            new OrderItem { OrderItemId = 11, OrderId = 4, ProductId = 10, Quantity = 2, UnitPrice = 18000, ItemDiscount = 2000, LineTotal = 34000 },

            // Đơn 5: Sandwich + Cơm cuộn + Pepsi
            new OrderItem { OrderItemId = 12, OrderId = 5, ProductId = 28, LotId = 6, Quantity = 1, UnitPrice = 20000, ItemDiscount = 0, LineTotal = 20000 },
            new OrderItem { OrderItemId = 13, OrderId = 5, ProductId = 27, LotId = 7, Quantity = 1, UnitPrice = 25000, ItemDiscount = 0, LineTotal = 25000 },
            new OrderItem { OrderItemId = 14, OrderId = 5, ProductId = 2, Quantity = 1, UnitPrice = 11000, ItemDiscount = 1000, LineTotal = 10000 },

            // Đơn 6: Coca x2
            new OrderItem { OrderItemId = 15, OrderId = 6, ProductId = 1, Quantity = 2, UnitPrice = 12000, ItemDiscount = 0, LineTotal = 24000 },

            // Đơn 7: Sữa tắm + Dầu gội (đã hủy)
            new OrderItem { OrderItemId = 16, OrderId = 7, ProductId = 33, Quantity = 1, UnitPrice = 42000, ItemDiscount = 0, LineTotal = 42000 },

            // Đơn 8: Bia Heineken x3 + Bia Sài Gòn x3 + Snack Lay's x2 + Kẹo Mentos x2
            new OrderItem { OrderItemId = 17, OrderId = 8, ProductId = 42, Quantity = 3, UnitPrice = 18000, ItemDiscount = 0, LineTotal = 54000 },
            new OrderItem { OrderItemId = 18, OrderId = 8, ProductId = 43, Quantity = 3, UnitPrice = 14000, ItemDiscount = 0, LineTotal = 42000 },
            new OrderItem { OrderItemId = 19, OrderId = 8, ProductId = 10, Quantity = 2, UnitPrice = 18000, ItemDiscount = 0, LineTotal = 36000 },
            new OrderItem { OrderItemId = 20, OrderId = 8, ProductId = 11, Quantity = 2, UnitPrice = 8000, ItemDiscount = 0, LineTotal = 16000 }
        );

        // Seed Returns
        modelBuilder.Entity<Return>().HasData(
            new Return
            {
                ReturnId = 1,
                OrderId = 1,
                OrderItemId = 2,
                CustomerId = 1,
                Reason = "Mì bị rách gói, không sử dụng được",
                QuantityReturn = 1,
                Status = "APPROVED",
                Resolution = "Đổi sản phẩm mới",
                RefundAmount = 5000,
                ApprovedBy = 2,
                CreatedAt = new DateTime(2026, 3, 25, 15, 0, 0, DateTimeKind.Utc),
                ResolvedAt = new DateTime(2026, 3, 25, 16, 0, 0, DateTimeKind.Utc)
            },
            new Return
            {
                ReturnId = 2,
                OrderId = 4,
                OrderItemId = 11,
                CustomerId = 4,
                Reason = "Snack hết hạn sử dụng",
                QuantityReturn = 1,
                Status = "APPROVED",
                Resolution = "Hoàn tiền",
                RefundAmount = 17000,
                ApprovedBy = 5,
                CreatedAt = new DateTime(2026, 3, 29, 10, 0, 0, DateTimeKind.Utc),
                ResolvedAt = new DateTime(2026, 3, 29, 11, 0, 0, DateTimeKind.Utc)
            },
            new Return
            {
                ReturnId = 3,
                OrderId = 2,
                OrderItemId = 6,
                CustomerId = 2,
                Reason = "Tokbokki bị hỏng bao bì",
                QuantityReturn = 1,
                Status = "PENDING",
                CreatedAt = new DateTime(2026, 3, 30, 9, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seed FlashSales
        modelBuilder.Entity<FlashSale>().HasData(
            // Flash sale Coca Cola - giảm 20%
            new FlashSale { FlashSaleId = 1, ProductId = 1, StoreId = 1, DiscountPct = 20, StartTime = new DateTime(2026, 3, 30, 12, 0, 0, DateTimeKind.Utc), EndTime = new DateTime(2026, 3, 30, 18, 0, 0, DateTimeKind.Utc), TriggeredBy = "MANUAL", IsActive = 'Y' },
            // Flash sale Mì Hảo Hảo - giảm 15%
            new FlashSale { FlashSaleId = 2, ProductId = 15, StoreId = 1, DiscountPct = 15, StartTime = new DateTime(2026, 3, 30, 12, 0, 0, DateTimeKind.Utc), EndTime = new DateTime(2026, 3, 30, 18, 0, 0, DateTimeKind.Utc), TriggeredBy = "MANUAL", IsActive = 'Y' },
            // Flash sale Cơm cuộn sắp hết hạn - giảm 40%
            new FlashSale { FlashSaleId = 3, ProductId = 27, StoreId = 1, DiscountPct = 40, StartTime = new DateTime(2026, 3, 30, 6, 0, 0, DateTimeKind.Utc), EndTime = new DateTime(2026, 3, 30, 23, 59, 0, DateTimeKind.Utc), TriggeredBy = "EXPIRY", LotId = 7, IsActive = 'Y' },
            // Flash sale đã kết thúc
            new FlashSale { FlashSaleId = 4, ProductId = 42, StoreId = 2, DiscountPct = 10, StartTime = new DateTime(2026, 3, 28, 18, 0, 0, DateTimeKind.Utc), EndTime = new DateTime(2026, 3, 28, 22, 0, 0, DateTimeKind.Utc), TriggeredBy = "MANUAL", IsActive = 'N' }
        );

        // Seed ProductReviews
        modelBuilder.Entity<ProductReview>().HasData(
            new ProductReview { ReviewId = 1, ProductId = 1, UserId = 1, UserName = "Nguyễn Văn An", Rating = 5, Comment = "Coca Cola luôn ngon, uống mát lạnh!", CreatedAt = new DateTime(2026, 3, 25, 18, 0, 0, DateTimeKind.Utc) },
            new ProductReview { ReviewId = 2, ProductId = 15, UserId = 2, UserName = "Trần Thị Bình", Rating = 4, Comment = "Mì Hảo Hảo vị chua cay rất đậm đà", CreatedAt = new DateTime(2026, 3, 26, 12, 0, 0, DateTimeKind.Utc) },
            new ProductReview { ReviewId = 3, ProductId = 29, UserId = 2, UserName = "Trần Thị Bình", Rating = 5, Comment = "Tokbokki ngon lắm, sốt cay vừa phải", CreatedAt = new DateTime(2026, 3, 27, 14, 0, 0, DateTimeKind.Utc) },
            new ProductReview { ReviewId = 4, ProductId = 42, UserId = 4, UserName = "Phạm Minh Dũng", Rating = 5, Comment = "Heineken chất lượng, uống rất mượt", CreatedAt = new DateTime(2026, 3, 28, 20, 0, 0, DateTimeKind.Utc) },
            new ProductReview { ReviewId = 5, ProductId = 45, UserId = 4, UserName = "Phạm Minh Dũng", Rating = 4, Comment = "Rượu vang Chile giá tốt, vị ổn", CreatedAt = new DateTime(2026, 3, 29, 10, 0, 0, DateTimeKind.Utc) },
            new ProductReview { ReviewId = 6, ProductId = 27, UserId = 5, UserName = "Hoàng Thị Em", Rating = 3, Comment = "Cơm cuộn tạm được, hơi ít nhân", CreatedAt = new DateTime(2026, 3, 30, 9, 0, 0, DateTimeKind.Utc) },
            new ProductReview { ReviewId = 7, ProductId = 20, UserId = 1, UserName = "Nguyễn Văn An", Rating = 5, Comment = "Sữa TH True Milk thơm ngon, tươi mát", CreatedAt = new DateTime(2026, 3, 26, 8, 0, 0, DateTimeKind.Utc) },
            new ProductReview { ReviewId = 8, ProductId = 36, UserId = 3, UserName = "Lê Hoàng Cường", Rating = 4, Comment = "Bút Thiên Long viết trơn, mực đều", CreatedAt = new DateTime(2026, 3, 27, 16, 0, 0, DateTimeKind.Utc) }
        );

        // Seed Coupons
        modelBuilder.Entity<Coupon>().HasData(
            new Coupon { CouponId = 1, Code = "WELCOME10", Description = "Giảm 10% cho khách hàng mới", DiscountType = "PERCENT", DiscountValue = 10, MinOrderAmount = 50000, MaxDiscountAmount = 30000, MaxUsage = 500, MaxUsagePerCustomer = 1, StartDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 6, 30, 23, 59, 0, DateTimeKind.Utc), IsActive = 'Y', CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Coupon { CouponId = 2, Code = "SAVE20K", Description = "Giảm 20.000đ cho đơn từ 100k", DiscountType = "FIXED", DiscountValue = 20000, MinOrderAmount = 100000, MaxUsage = 200, MaxUsagePerCustomer = 2, StartDate = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 5, 15, 23, 59, 0, DateTimeKind.Utc), IsActive = 'Y', CreatedAt = new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Utc) },
            new Coupon { CouponId = 3, Code = "VIP25", Description = "VIP - Giảm 25% (max 50k)", DiscountType = "PERCENT", DiscountValue = 25, MinOrderAmount = 200000, MaxDiscountAmount = 50000, MaxUsage = 100, MaxUsagePerCustomer = 3, StartDate = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 6, 1, 23, 59, 0, DateTimeKind.Utc), IsActive = 'Y', CreatedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Coupon { CouponId = 4, Code = "DRINK15", Description = "Giảm 15% cho Nước giải khát", DiscountType = "PERCENT", DiscountValue = 15, MinOrderAmount = 30000, MaxDiscountAmount = 20000, MaxUsage = 300, MaxUsagePerCustomer = 2, CategoryId = 1, StartDate = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 5, 15, 23, 59, 0, DateTimeKind.Utc), IsActive = 'Y', CreatedAt = new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Coupon { CouponId = 5, Code = "SNACK50", Description = "Giảm 50% Bánh kẹo (max 15k)", DiscountType = "PERCENT", DiscountValue = 50, MinOrderAmount = 20000, MaxDiscountAmount = 15000, MaxUsage = 150, MaxUsagePerCustomer = 1, CategoryId = 2, StartDate = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 4, 25, 23, 59, 0, DateTimeKind.Utc), IsActive = 'Y', CreatedAt = new DateTime(2026, 4, 10, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}