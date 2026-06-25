using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Orders;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Domain.Enums;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly AppDbContext _context;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper, AppDbContext context)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    public async Task<ApiResponse<OrderDetailDto>> CreateAsync(
        int customerId, CreateOrderDto dto)
    {
        // 1. Kiem tra ton kho truoc
        foreach (var item in dto.Items)
        {
            var inv = await _context.Inventories
                .FirstOrDefaultAsync(i =>
                    i.ProductId == item.ProductId &&
                    i.StoreId == dto.StoreId);

            if (inv == null || inv.Quantity < item.Quantity)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                return ApiResponse<OrderDetailDto>.Fail(
                    $"Khong du ton kho cho san pham: {product?.Name ?? item.ProductId.ToString()}. " +
                    $"Hien co: {inv?.Quantity ?? 0}, Yeu cau: {item.Quantity}");
            }
        }

        // 2. Lay gia san pham (co tinh Flash Sale)
        decimal subtotal = 0;
        var orderItems = new List<OrderItem>();

        foreach (var item in dto.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null)
                return ApiResponse<OrderDetailDto>.Fail(
                    $"Khong tim thay san pham ID={item.ProductId}");

            var unitPrice = product.UnitPrice;
            decimal itemDiscount = 0;

            // Kiem tra Flash Sale
            var flashSale = await _context.FlashSales
                .FirstOrDefaultAsync(fs =>
                    fs.ProductId == item.ProductId &&
                    fs.StoreId == dto.StoreId &&
                    fs.IsActive == 'Y' &&
                    fs.StartTime <= DateTime.Now &&
                    fs.EndTime >= DateTime.Now);

            if (flashSale != null)
            {
                itemDiscount = Math.Round(
                    unitPrice * item.Quantity * flashSale.DiscountPct / 100, 0);
            }

            var lineTotal = (unitPrice * item.Quantity) - itemDiscount;

            orderItems.Add(new OrderItem
            {
                ProductId = item.ProductId,
                LotId = item.LotId,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                ItemDiscount = itemDiscount,
                LineTotal = lineTotal
            });

            subtotal += lineTotal;
        }

        // NEW: Calculate shipping and discount
        decimal shippingFee = dto.OrderType == "ONLINE" ? 15000 : 0;
        decimal discountAmount = 0;
        int? appliedCouponId = null;

        if (!string.IsNullOrEmpty(dto.CouponCode))
        {
            var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == dto.CouponCode.ToUpper() && c.IsActive == 'Y');
            if (coupon != null && DateTime.Now >= coupon.StartDate && DateTime.Now <= coupon.EndDate && coupon.CurrentUsage < coupon.MaxUsage && (subtotal + shippingFee) >= (coupon.MinOrderAmount ?? 0))
            {
                int userUsage = await _context.CouponUsages.CountAsync(u => u.CouponId == coupon.CouponId && u.CustomerId == customerId);
                if (userUsage < coupon.MaxUsagePerCustomer)
                {
                    appliedCouponId = coupon.CouponId;
                    if (coupon.DiscountType == "PERCENT")
                    {
                        discountAmount = Math.Round((subtotal + shippingFee) * coupon.DiscountValue / 100);
                        if (coupon.MaxDiscountAmount.HasValue && discountAmount > coupon.MaxDiscountAmount.Value)
                            discountAmount = coupon.MaxDiscountAmount.Value;
                    }
                    else
                    {
                        discountAmount = coupon.DiscountValue;
                    }
                    
                    if (discountAmount > (subtotal + shippingFee))
                        discountAmount = subtotal + shippingFee;
                }
            }
        }

        // 3. Tao Order (trigger TRG_ORDER_TOTAL se tinh TOTAL_AMOUNT)
        var order = new Order
        {
            CustomerId = customerId,
            StoreId = dto.StoreId,
            OrderType = dto.OrderType,
            Status = OrderStatuses.Pending,
            Subtotal = subtotal,
            ShippingFee = shippingFee,
            DiscountAmount = discountAmount,
            TotalAmount = subtotal + shippingFee - discountAmount, // Trigger se tinh lai
            PaymentMethod = dto.PaymentMethod,
            PaymentStatus = PaymentStatuses.Unpaid,
            DeliveryAddressId = dto.DeliveryAddressId,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        // Record coupon usage
        if (appliedCouponId.HasValue && discountAmount > 0)
        {
            var couponUsage = new CouponUsage
            {
                CouponId = appliedCouponId.Value,
                CustomerId = customerId,
                OrderId = order.OrderId,
                DiscountApplied = discountAmount,
                UsedAt = DateTime.UtcNow
            };
            await _context.CouponUsages.AddAsync(couponUsage);
            
            var couponToUpdate = await _context.Coupons.FindAsync(appliedCouponId.Value);
            if (couponToUpdate != null)
            {
                couponToUpdate.CurrentUsage += 1;
                _context.Coupons.Update(couponToUpdate);
            }
        }

        // 4. Them OrderItems (trigger TRG_INV_ON_ORDER se tru kho)
        foreach (var oi in orderItems)
        {
            oi.OrderId = order.OrderId;
            await _context.OrderItems.AddAsync(oi);
        }
        await _context.SaveChangesAsync();

        // 5. Load lai order voi details
        var result = await _unitOfWork.Orders.GetWithDetailsAsync(order.OrderId);
        var resultDto = _mapper.Map<OrderDetailDto>(result);

        return ApiResponse<OrderDetailDto>.Ok(resultDto, "Tao don hang thanh cong");
    }

    public async Task<ApiResponse<OrderDetailDto>> GetByIdAsync(int orderId)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            return ApiResponse<OrderDetailDto>.Fail("Khong tim thay don hang");

        var dto = _mapper.Map<OrderDetailDto>(order);
        return ApiResponse<OrderDetailDto>.Ok(dto);
    }

    public async Task<ApiResponse<PagedResult<OrderDto>>> GetByCustomerAsync(
        int customerId, int page = 1, int pageSize = 10)
    {
        var (items, totalCount) = await _unitOfWork.Orders
            .GetByCustomerAsync(customerId, page, pageSize);

        var dtos = _mapper.Map<List<OrderDto>>(items);

        return ApiResponse<PagedResult<OrderDto>>.Ok(new PagedResult<OrderDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<ApiResponse<PagedResult<OrderDto>>> GetByStoreAsync(
        int storeId, string? status = null, int page = 1, int pageSize = 20)
    {
        var (items, totalCount) = await _unitOfWork.Orders
            .GetByStoreAsync(storeId, status, page, pageSize);

        var dtos = _mapper.Map<List<OrderDto>>(items);

        return ApiResponse<PagedResult<OrderDto>>.Ok(new PagedResult<OrderDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<ApiResponse<OrderDetailDto>> UpdateStatusAsync(
        int orderId, string newStatus)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null)
            return ApiResponse<OrderDetailDto>.Fail("Khong tim thay don hang");

        order.Status = newStatus;
        if (newStatus == OrderStatuses.Completed)
        {
            order.CompletedAt = DateTime.UtcNow;
            order.PaymentStatus = PaymentStatuses.Paid;
        }

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        var result = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        var dto = _mapper.Map<OrderDetailDto>(result);
        return ApiResponse<OrderDetailDto>.Ok(dto, "Cap nhat trang thai thanh cong");
    }

    public async Task<ApiResponse<bool>> CancelAsync(int orderId, int customerId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null)
            return ApiResponse<bool>.Fail("Không tìm thấy đơn hàng");

        if (order.CustomerId != customerId)
            return ApiResponse<bool>.Fail("Bạn không có quyền hủy đơn hàng này");

        // Cho phép hủy PENDING và PROCESSING
        if (order.Status != "PENDING" && order.Status != "PROCESSING")
            return ApiResponse<bool>.Fail("Chỉ có thể hủy đơn hàng ở trạng thái Chờ xác nhận hoặc Đang xử lý");

        order.Status = "CANCELLED";
        order.PaymentStatus = order.PaymentStatus == "PAID" ? "REFUNDED" : "CANCELLED";

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Hủy đơn hàng thành công");
    }

    public async Task<ApiResponse<PagedResult<OrderDto>>> GetAllAsync(
    string? status = null, int page = 1, int pageSize = 50)
    {
        var query = _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Store)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(o => o.Status == status);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = _mapper.Map<List<OrderDto>>(items);

        return ApiResponse<PagedResult<OrderDto>>.Ok(new PagedResult<OrderDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<ApiResponse<OrderDetailDto>> GetOrderDetailAsync(int orderId, int customerId)
    {
        // Single query with eager loading - fixes N+1 problem
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Store)
            .Include(o => o.DeliveryAddress)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == customerId);

        if (order == null)
            return ApiResponse<OrderDetailDto>.Fail("Không tìm thấy đơn hàng");

        // Build delivery address string
        string? deliveryAddress = null;
        if (order.DeliveryAddress != null)
        {
            var addr = order.DeliveryAddress;
            deliveryAddress = $"{addr.Street}, {addr.District}, {addr.City}";
        }

        var itemDtos = order.OrderItems.Select(item => new OrderItemDto
        {
            OrderItemId = item.OrderItemId,
            ProductId = item.ProductId,
            ProductName = item.Product?.Name ?? "Sản phẩm không xác định",
            ProductImage = item.Product?.ImageUrl,
            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,
            ItemDiscount = item.ItemDiscount,
            LineTotal = item.LineTotal
        }).ToList();

        return ApiResponse<OrderDetailDto>.Ok(new OrderDetailDto
        {
            OrderId = order.OrderId,
            OrderType = order.OrderType,
            Status = order.Status,
            Subtotal = order.Subtotal,
            ShippingFee = order.ShippingFee,
            DiscountAmount = order.DiscountAmount,
            TotalAmount = order.TotalAmount,
            PaymentMethod = order.PaymentMethod,
            PaymentStatus = order.PaymentStatus,
            Notes = order.Notes,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.FullName ?? (order.CustomerId.HasValue ? $"Khách hàng #{order.CustomerId}" : "Khách vãng lai"),
            QrCode = order.QrCode,
            CreatedAt = order.CreatedAt,
            CompletedAt = order.CompletedAt,
            StoreName = order.Store?.Name ?? "",
            DeliveryAddress = deliveryAddress,
            Items = itemDtos
        });
    }

    public async Task<ApiResponse<string>> CancelOrderAsync(int orderId, int customerId)
    {
        var orders = await _unitOfWork.Orders
            .FindAsync(o => o.OrderId == orderId && o.CustomerId == customerId);
        var order = orders.FirstOrDefault();

        if (order == null)
            return ApiResponse<string>.Fail("Không tìm thấy đơn hàng");

        if (order.Status != "PENDING" && order.Status != "PROCESSING")
            return ApiResponse<string>.Fail("Không thể hủy đơn hàng ở trạng thái này");

        order.Status = "CANCELLED";
        order.PaymentStatus = order.PaymentStatus == "PAID" ? "REFUNDED" : "CANCELLED";

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<string>.Ok("Hủy đơn hàng thành công", "Hủy đơn hàng thành công");
    }
}
