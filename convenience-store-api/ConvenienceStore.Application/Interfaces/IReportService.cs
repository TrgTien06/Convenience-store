namespace ConvenienceStore.Application.Interfaces;

public interface IReportService
{
    Task<byte[]> ExportRevenueReportAsync(int? storeId, DateTime fromDate, DateTime toDate);
    Task<byte[]> ExportInventoryReportAsync(int? storeId);
    Task<byte[]> ExportTopProductsReportAsync(int? storeId, DateTime fromDate, DateTime toDate, int topN = 20);
    Task<byte[]> ExportOrdersReportAsync(DateTime fromDate, DateTime toDate, string? status = null);
}
