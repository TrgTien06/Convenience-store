namespace ConvenienceStore.Domain.Enums;

public static class OrderTypes
{
    public const string Online = "ONLINE";
    public const string Offline = "OFFLINE";
    public const string ClickCollect = "CLICK_COLLECT";
}

public static class OrderStatuses
{
    public const string Pending = "PENDING";
    public const string Preparing = "PREPARING";
    public const string Delivering = "DELIVERING";
    public const string Completed = "COMPLETED";
    public const string Cancelled = "CANCELLED";
}

public static class PaymentMethods
{
    public const string Cash = "CASH";
    public const string Momo = "MOMO";
    public const string VnPay = "VNPAY";
    public const string Cod = "COD";
}

public static class PaymentStatuses
{
    public const string Unpaid = "UNPAID";
    public const string Paid = "PAID";
    public const string Refunded = "REFUNDED";
}

public static class StaffRoles
{
    public const string Admin = "ADMIN";
    public const string Manager = "MANAGER";
    public const string Cashier = "CASHIER";
    public const string Picker = "PICKER";
}

public static class ReturnStatuses
{
    public const string Pending = "PENDING";
    public const string Approved = "APPROVED";
    public const string Rejected = "REJECTED";
    public const string Completed = "COMPLETED";
}

public static class Resolutions
{
    public const string Refund = "REFUND";
    public const string Exchange = "EXCHANGE";
    public const string StoreCredit = "STORE_CREDIT";
}
