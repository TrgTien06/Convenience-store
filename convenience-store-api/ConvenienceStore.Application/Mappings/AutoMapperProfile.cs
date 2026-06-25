using AutoMapper;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Application.DTOs.Products;
using ConvenienceStore.Application.DTOs.Orders;
using ConvenienceStore.Application.DTOs.Inventory;
using ConvenienceStore.Application.DTOs.FlashSales;

namespace ConvenienceStore.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Product
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.InStock, o => o.Ignore())
            .ForMember(d => d.SalePrice, o => o.Ignore())
            .ForMember(d => d.DiscountPct, o => o.Ignore())
            .ForMember(d => d.IsOnSale, o => o.Ignore());

        CreateMap<Product, ProductDetailDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.AvailableQty, o => o.Ignore())
            .ForMember(d => d.InStock, o => o.Ignore())
            .ForMember(d => d.SalePrice, o => o.Ignore())
            .ForMember(d => d.DiscountPct, o => o.Ignore())
            .ForMember(d => d.IsOnSale, o => o.Ignore())
            .ForMember(d => d.RelatedProducts, o => o.Ignore());

        CreateMap<CreateProductDto, Product>();

        // Order
        CreateMap<Order, OrderDto>()
            .ForMember(d => d.StoreName, o => o.MapFrom(s => s.Store.Name))
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.FullName : "Khách vãng lai"))
            .ForMember(d => d.ItemCount, o => o.MapFrom(s => s.OrderItems.Count));

        CreateMap<Order, OrderDetailDto>()
            .ForMember(d => d.StoreName, o => o.MapFrom(s => s.Store.Name))
            .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer != null ? s.Customer.FullName : "Khách vãng lai"))
            .ForMember(d => d.DeliveryAddress, o => o.MapFrom(s =>
                s.DeliveryAddress != null
                    ? s.DeliveryAddress.Street + ", " +
                      s.DeliveryAddress.District + ", " +
                      s.DeliveryAddress.City
                    : null));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ProductImage, o => o.MapFrom(s => s.Product.ImageUrl));

        // Inventory
        CreateMap<Inventory, InventoryDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.Sku, o => o.MapFrom(s => s.Product.Sku))
            .ForMember(d => d.StoreName, o => o.MapFrom(s => s.Store.Name))
            .ForMember(d => d.IsLowStock,
                o => o.MapFrom(s => s.Quantity < s.LowStockThreshold));

        // FlashSale
        CreateMap<FlashSale, FlashSaleDto>()
            .ForMember(d => d.ProductName, o => o.MapFrom(s => s.Product.Name))
            .ForMember(d => d.ProductImage, o => o.MapFrom(s => s.Product.ImageUrl))
            .ForMember(d => d.OriginalPrice, o => o.MapFrom(s => s.Product.UnitPrice))
            .ForMember(d => d.SalePrice, o => o.MapFrom(s =>
                Math.Round(s.Product.UnitPrice * (1 - s.DiscountPct / 100), 0)));
    }
}
