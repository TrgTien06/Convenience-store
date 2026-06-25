using System.Data;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Dashboard;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    // ===== VIEWS =====

    public async Task<ApiResponse<List<ProductOverviewDto>>> GetProductOverviewAsync()
    {
        var sql = @"SELECT ""PRODUCT_ID"", ""SKU"", ""PRODUCT_NAME"", ""CATEGORY_NAME"",
                    ""UNIT_PRICE"", ""COST_PRICE"", ""PROFIT_PER_UNIT"", ""UNIT"", ""IS_ACTIVE"",
                    ""TOTAL_STOCK"", ""STOCK_STATUS"" FROM V_PRODUCT_OVERVIEW ORDER BY ""PRODUCT_ID""";

        var result = new List<ProductOverviewDto>();
        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new ProductOverviewDto
                {
                    ProductId = reader.GetInt32(0),
                    Sku = reader.GetString(1),
                    ProductName = reader.GetString(2),
                    CategoryName = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    UnitPrice = reader.GetDecimal(4),
                    CostPrice = reader.GetDecimal(5),
                    ProfitPerUnit = reader.GetDecimal(6),
                    Unit = reader.GetString(7),
                    IsActive = reader.GetString(8)[0],
                    TotalStock = reader.GetDecimal(9),
                    StockStatus = reader.GetString(10)
                });
            }
        }
        finally { await conn.CloseAsync(); }

        return ApiResponse<List<ProductOverviewDto>>.Ok(result);
    }

    public async Task<ApiResponse<List<CustomerOrderStatsDto>>> GetCustomerStatsAsync()
    {
        var sql = @"SELECT ""CUSTOMER_ID"", ""FULL_NAME"", ""PHONE"", ""EMAIL"", ""LOYALTY_POINTS"",
                    ""TOTAL_ORDERS"", ""COMPLETED_ORDERS"", ""CANCELLED_ORDERS"", ""TOTAL_SPENT"",
                    ""CUSTOMER_TIER"" FROM V_CUSTOMER_ORDER_STATS ORDER BY ""TOTAL_SPENT"" DESC";

        var result = new List<CustomerOrderStatsDto>();
        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new CustomerOrderStatsDto
                {
                    CustomerId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                    LoyaltyPoints = reader.GetInt32(4),
                    TotalOrders = reader.GetInt32(5),
                    CompletedOrders = reader.GetInt32(6),
                    CancelledOrders = reader.GetInt32(7),
                    TotalSpent = reader.GetDecimal(8),
                    CustomerTier = reader.GetString(9)
                });
            }
        }
        finally { await conn.CloseAsync(); }

        return ApiResponse<List<CustomerOrderStatsDto>>.Ok(result);
    }

    public async Task<ApiResponse<List<StoreRevenueDto>>> GetStoreRevenueRankingAsync()
    {
        var sql = @"SELECT ""RANK_NO"", ""STORE_ID"", ""STORE_NAME"", ""ADDRESS"",
                    ""TOTAL_ORDERS"", ""TOTAL_REVENUE"", ""TOTAL_DISCOUNT"", ""AVG_ORDER_VALUE""
                    FROM V_STORE_REVENUE_RANKING";

        var result = new List<StoreRevenueDto>();
        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new StoreRevenueDto
                {
                    RankNo = Convert.ToInt32(reader.GetDecimal(0)),
                    StoreId = reader.GetInt32(1),
                    StoreName = reader.GetString(2),
                    Address = reader.GetString(3),
                    TotalOrders = Convert.ToInt32(reader.GetDecimal(4)),
                    TotalRevenue = reader.GetDecimal(5),
                    TotalDiscount = reader.GetDecimal(6),
                    AvgOrderValue = reader.GetDecimal(7)
                });
            }
        }
        finally { await conn.CloseAsync(); }

        return ApiResponse<List<StoreRevenueDto>>.Ok(result);
    }

    public async Task<ApiResponse<List<ExpiringProductDto>>> GetExpiringProductsAsync(int? storeId = null)
    {
        var sql = @"SELECT ""LOT_ID"", ""LOT_NUMBER"", ""PRODUCT_NAME"", ""STORE_NAME"",
                    ""STORE_ID"", ""EXP_DATE"", ""REMAINING_QTY"", ""DAYS_UNTIL_EXPIRY"",
                    ""EXPIRY_STATUS"" FROM V_EXPIRING_PRODUCTS";

        if (storeId.HasValue)
            sql += $@" WHERE ""STORE_ID"" = {storeId.Value}";

        sql += @" ORDER BY ""DAYS_UNTIL_EXPIRY"" ASC";

        var result = new List<ExpiringProductDto>();
        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new ExpiringProductDto
                {
                    LotId = reader.GetInt32(0),
                    LotNumber = reader.GetString(1),
                    ProductName = reader.GetString(2),
                    StoreName = reader.GetString(3),
                    StoreId = reader.GetInt32(4),
                    ExpDate = reader.GetDateTime(5),
                    RemainingQty = reader.GetDecimal(6),
                    DaysUntilExpiry = Convert.ToInt32(reader.GetDecimal(7)),
                    ExpiryStatus = reader.GetString(8)
                });
            }
        }
        finally { await conn.CloseAsync(); }

        return ApiResponse<List<ExpiringProductDto>>.Ok(result);
    }

    // ===== FUNCTIONS =====

    public async Task<ApiResponse<decimal>> GetRevenueAsync(int storeId, DateTime fromDate, DateTime toDate)
    {
        var sql = $@"SELECT FN_GET_REVENUE(:storeId, :fromDate, :toDate) FROM DUAL";

        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            var p1 = new OracleParameter("storeId", OracleDbType.Int32) { Value = storeId };
            var p2 = new OracleParameter("fromDate", OracleDbType.Date) { Value = fromDate };
            var p3 = new OracleParameter("toDate", OracleDbType.Date) { Value = toDate };
            cmd.Parameters.Add(p1);
            cmd.Parameters.Add(p2);
            cmd.Parameters.Add(p3);

            var result = await cmd.ExecuteScalarAsync();
            var revenue = Convert.ToDecimal(result);
            return ApiResponse<decimal>.Ok(revenue);
        }
        finally { await conn.CloseAsync(); }
    }

    public async Task<ApiResponse<int>> CalculateLoyaltyPointsAsync(decimal totalAmount)
    {
        var sql = $@"SELECT FN_CALCULATE_LOYALTY_POINTS(:amount) FROM DUAL";

        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.Add(new OracleParameter("amount", OracleDbType.Decimal) { Value = totalAmount });

            var result = await cmd.ExecuteScalarAsync();
            return ApiResponse<int>.Ok(Convert.ToInt32(result));
        }
        finally { await conn.CloseAsync(); }
    }

    public async Task<ApiResponse<string>> CheckStockAsync(int productId, int storeId, decimal quantity)
    {
        var sql = $@"SELECT FN_CHECK_STOCK(:productId, :storeId, :quantity) FROM DUAL";

        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.Add(new OracleParameter("productId", OracleDbType.Int32) { Value = productId });
            cmd.Parameters.Add(new OracleParameter("storeId", OracleDbType.Int32) { Value = storeId });
            cmd.Parameters.Add(new OracleParameter("quantity", OracleDbType.Decimal) { Value = quantity });

            var result = await cmd.ExecuteScalarAsync();
            var available = result?.ToString() ?? "N";
            return ApiResponse<string>.Ok(available, available == "Y" ? "Con hang" : "Het hang");
        }
        finally { await conn.CloseAsync(); }
    }

    public async Task<ApiResponse<string>> GenerateOrderCodeAsync(int storeId)
    {
        var sql = $@"SELECT FN_GENERATE_ORDER_CODE(:storeId) FROM DUAL";

        var conn = _context.Database.GetDbConnection();
        await conn.OpenAsync();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.Parameters.Add(new OracleParameter("storeId", OracleDbType.Int32) { Value = storeId });

            var result = await cmd.ExecuteScalarAsync();
            return ApiResponse<string>.Ok(result?.ToString() ?? "");
        }
        finally { await conn.CloseAsync(); }
    }

    // ===== PROCEDURES =====

    public async Task<ApiResponse<string>> PlaceOrderAsync(int orderId)
    {
        var conn = _context.Database.GetDbConnection() as OracleConnection;
        await conn!.OpenAsync();
        try
        {
            using var cmd = new OracleCommand("SP_PLACE_ORDER", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new OracleParameter("p_order_id", OracleDbType.Int32) { Value = orderId });
            cmd.Parameters.Add(new OracleParameter("p_result", OracleDbType.Varchar2, 500) { Direction = ParameterDirection.Output });

            await cmd.ExecuteNonQueryAsync();
            var result = cmd.Parameters["p_result"].Value?.ToString() ?? "";

            if (result.StartsWith("THANH_CONG"))
                return ApiResponse<string>.Ok(result);
            else
                return ApiResponse<string>.Fail(result);
        }
        finally { await conn.CloseAsync(); }
    }

    public async Task<ApiResponse<int>> AutoFlashSaleExpiryAsync(int daysBefore = 3, int discountPct = 30)
    {
        var conn = _context.Database.GetDbConnection() as OracleConnection;
        await conn!.OpenAsync();
        try
        {
            using var cmd = new OracleCommand("SP_AUTO_FLASH_SALE_EXPIRY", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new OracleParameter("p_days_before_expiry", OracleDbType.Int32) { Value = daysBefore });
            cmd.Parameters.Add(new OracleParameter("p_discount_pct", OracleDbType.Int32) { Value = discountPct });
            cmd.Parameters.Add(new OracleParameter("p_count", OracleDbType.Int32) { Direction = ParameterDirection.Output });

            await cmd.ExecuteNonQueryAsync();
            var count = Convert.ToInt32(((OracleDecimal)cmd.Parameters["p_count"].Value).ToInt32());

            return ApiResponse<int>.Ok(count, $"Da tao {count} flash sale tu dong");
        }
        finally { await conn.CloseAsync(); }
    }

    public async Task<ApiResponse<string>> ProcessReturnAsync(int returnId, int staffId, string resolution)
    {
        var conn = _context.Database.GetDbConnection() as OracleConnection;
        await conn!.OpenAsync();
        try
        {
            using var cmd = new OracleCommand("SP_PROCESS_RETURN", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new OracleParameter("p_return_id", OracleDbType.Int32) { Value = returnId });
            cmd.Parameters.Add(new OracleParameter("p_staff_id", OracleDbType.Int32) { Value = staffId });
            cmd.Parameters.Add(new OracleParameter("p_resolution", OracleDbType.Varchar2) { Value = resolution });
            cmd.Parameters.Add(new OracleParameter("p_result", OracleDbType.Varchar2, 500) { Direction = ParameterDirection.Output });

            await cmd.ExecuteNonQueryAsync();
            var result = cmd.Parameters["p_result"].Value?.ToString() ?? "";

            if (result.StartsWith("THANH_CONG"))
                return ApiResponse<string>.Ok(result);
            else
                return ApiResponse<string>.Fail(result);
        }
        finally { await conn.CloseAsync(); }
    }

    // ===== PACKAGE =====

    public async Task<ApiResponse<StoreSummaryDto>> GetStoreSummaryAsync(int storeId, DateTime fromDate, DateTime toDate)
    {
        var conn = _context.Database.GetDbConnection() as OracleConnection;
        await conn!.OpenAsync();
        try
        {
            using var cmd = new OracleCommand("PKG_STORE_MANAGEMENT.GENERATE_SUMMARY_REPORT", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new OracleParameter("p_store_id", OracleDbType.Int32) { Value = storeId });
            cmd.Parameters.Add(new OracleParameter("p_from_date", OracleDbType.Date) { Value = fromDate });
            cmd.Parameters.Add(new OracleParameter("p_to_date", OracleDbType.Date) { Value = toDate });
            cmd.Parameters.Add(new OracleParameter("p_total_revenue", OracleDbType.Decimal) { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new OracleParameter("p_total_orders", OracleDbType.Int32) { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new OracleParameter("p_total_customers", OracleDbType.Int32) { Direction = ParameterDirection.Output });
            cmd.Parameters.Add(new OracleParameter("p_avg_order_value", OracleDbType.Decimal) { Direction = ParameterDirection.Output });

            await cmd.ExecuteNonQueryAsync();

            var summary = new StoreSummaryDto
            {
                TotalRevenue = ((OracleDecimal)cmd.Parameters["p_total_revenue"].Value).Value,
                TotalOrders = ((OracleDecimal)cmd.Parameters["p_total_orders"].Value).ToInt32(),
                TotalCustomers = ((OracleDecimal)cmd.Parameters["p_total_customers"].Value).ToInt32(),
                AvgOrderValue = ((OracleDecimal)cmd.Parameters["p_avg_order_value"].Value).Value
            };

            return ApiResponse<StoreSummaryDto>.Ok(summary);
        }
        finally { await conn.CloseAsync(); }
    }

    public async Task<ApiResponse<List<TopProductDto>>> GetTopProductsAsync(int storeId, int topN = 5)
    {
        var conn = _context.Database.GetDbConnection() as OracleConnection;
        await conn!.OpenAsync();
        try
        {
            using var cmd = new OracleCommand("PKG_STORE_MANAGEMENT.GET_TOP_PRODUCTS", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add(new OracleParameter("p_store_id", OracleDbType.Int32) { Value = storeId });
            cmd.Parameters.Add(new OracleParameter("p_top_n", OracleDbType.Int32) { Value = topN });
            cmd.Parameters.Add(new OracleParameter("RETURN_VALUE", OracleDbType.RefCursor) { Direction = ParameterDirection.ReturnValue });

            await cmd.ExecuteNonQueryAsync();

            var result = new List<TopProductDto>();
            var refCursor = (OracleRefCursor)cmd.Parameters["RETURN_VALUE"].Value;
            using var reader = refCursor.GetDataReader();
            while (await reader.ReadAsync())
            {
                result.Add(new TopProductDto
                {
                    RankNo = Convert.ToInt32(reader.GetDecimal(0)),
                    ProductName = reader.GetString(1),
                    TotalSold = reader.GetDecimal(2),
                    TotalRevenue = reader.GetDecimal(3)
                });
            }

            return ApiResponse<List<TopProductDto>>.Ok(result);
        }
        finally { await conn.CloseAsync(); }
    }

    public async Task<ApiResponse<string>> UpdateCustomerTiersAsync()
    {
        var conn = _context.Database.GetDbConnection() as OracleConnection;
        await conn!.OpenAsync();
        try
        {
            using var cmd = new OracleCommand("PKG_STORE_MANAGEMENT.UPDATE_CUSTOMER_TIERS", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            await cmd.ExecuteNonQueryAsync();
            return ApiResponse<string>.Ok("Cap nhat hang khach hang thanh cong");
        }
        finally { await conn.CloseAsync(); }
    }
}
