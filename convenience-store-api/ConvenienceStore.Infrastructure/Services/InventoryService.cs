using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Inventory;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly AppDbContext _context;

    public InventoryService(IUnitOfWork unitOfWork, IMapper mapper, AppDbContext context)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    public async Task<ApiResponse<PagedResult<InventoryDto>>> GetByStoreAsync(
        int storeId, int page = 1, int pageSize = 50)
    {
        var query = _context.Inventories
            .Include(i => i.Product)
            .Include(i => i.Store)
            .Where(i => i.StoreId == storeId)
            .OrderBy(i => i.Product.Name);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = _mapper.Map<List<InventoryDto>>(items);

        return ApiResponse<PagedResult<InventoryDto>>.Ok(new PagedResult<InventoryDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<ApiResponse<List<LowStockDto>>> GetLowStockAsync(int? storeId = null)
    {
        var query = _context.Inventories
            .Include(i => i.Product)
            .Include(i => i.Store)
            .Where(i => i.Quantity < i.LowStockThreshold &&
                        i.Product.IsActive == 'Y')
            .AsQueryable();

        if (storeId.HasValue)
            query = query.Where(i => i.StoreId == storeId.Value);

        var items = await query.OrderBy(i => i.Quantity).ToListAsync();

        var dtos = items.Select(i => new LowStockDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product.Name,
            Sku = i.Product.Sku,
            StoreName = i.Store.Name,
            Quantity = i.Quantity,
            Threshold = i.LowStockThreshold,
            StockPct = i.LowStockThreshold > 0
                ? Math.Round(i.Quantity / i.LowStockThreshold * 100, 1)
                : 0
        }).ToList();

        return ApiResponse<List<LowStockDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<List<ExpiringLotDto>>> GetExpiringLotsAsync(
        int? storeId = null)
    {
        var query = _context.ProductLots
            .Include(pl => pl.Product)
            .Include(pl => pl.Store)
            .Where(pl => pl.ExpDate >= DateTime.Today &&
                         pl.ExpDate <= DateTime.Today.AddDays(7) &&
                         pl.RemainingQty > 0)
            .AsQueryable();

        if (storeId.HasValue)
            query = query.Where(pl => pl.StoreId == storeId.Value);

        var items = await query.OrderBy(pl => pl.ExpDate).ToListAsync();

        var dtos = items.Select(pl => new ExpiringLotDto
        {
            LotId = pl.LotId,
            LotNumber = pl.LotNumber,
            ProductName = pl.Product.Name,
            StoreName = pl.Store.Name,
            ExpDate = pl.ExpDate,
            RemainingQty = pl.RemainingQty,
            DaysToExpire = (pl.ExpDate - DateTime.Today).TotalDays,
            Urgency = (pl.ExpDate - DateTime.Today).TotalDays <= 1 ? "CRITICAL"
                    : (pl.ExpDate - DateTime.Today).TotalDays <= 3 ? "WARNING"
                    : "NOTICE"
        }).ToList();

        return ApiResponse<List<ExpiringLotDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<InventoryDto>> GetProductStockAsync(
        int productId, int storeId)
    {
        var inv = await _context.Inventories
            .Include(i => i.Product)
            .Include(i => i.Store)
            .FirstOrDefaultAsync(i =>
                i.ProductId == productId && i.StoreId == storeId);

        if (inv == null)
            return ApiResponse<InventoryDto>.Fail("Khong tim thay ton kho");

        var dto = _mapper.Map<InventoryDto>(inv);
        return ApiResponse<InventoryDto>.Ok(dto);
    }
    
        public async Task<ApiResponse<PagedResult<InventoryDto>>> GetAllAsync(
        int? storeId = null, int page = 1, int pageSize = 100)
    {
        var query = _context.Inventories
            .Include(i => i.Product)
            .Include(i => i.Store)
            .AsQueryable();

        if (storeId.HasValue)
            query = query.Where(i => i.StoreId == storeId.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(i => i.Product.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = _mapper.Map<List<InventoryDto>>(items);

        return ApiResponse<PagedResult<InventoryDto>>.Ok(new PagedResult<InventoryDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }
}
