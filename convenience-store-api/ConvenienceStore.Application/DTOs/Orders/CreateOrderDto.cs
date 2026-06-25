namespace ConvenienceStore.Application.DTOs.Orders;

public class CreateOrderDto
{
    public int StoreId { get; set; }
    public string OrderType { get; set; } = "ONLINE";
    public string? PaymentMethod { get; set; }
    public int? DeliveryAddressId { get; set; }
    public string? Notes { get; set; }
    public string? CouponCode { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public int ProductId { get; set; }
    public int? LotId { get; set; }
    public decimal Quantity { get; set; }
}
