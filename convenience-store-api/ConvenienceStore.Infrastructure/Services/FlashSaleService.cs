using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.FlashSales;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class FlashSaleService : IFlashSaleService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly AppDbContext _context;

    public FlashSaleService(IUnitOfWork unitOfWork, IMapper mapper, AppDbContext context)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    public async Task<ApiResponse<List<FlashSaleDto>>> GetActiveAsync(int? storeId = null)
    {
        var query = _context.FlashSales
            .Include(fs => fs.Product)
            .Include(fs => fs.Store)
            .Where(fs => fs.IsActive == 'Y' &&
                         fs.StartTime <= DateTime.Now &&
                         fs.EndTime >= DateTime.Now)
            .AsQueryable();

        if (storeId.HasValue)
            query = query.Where(fs => fs.StoreId == storeId.Value);

        var items = await query
            .OrderBy(fs => fs.EndTime)
            .ToListAsync();

        var dtos = _mapper.Map<List<FlashSaleDto>>(items);
        return ApiResponse<List<FlashSaleDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<FlashSaleDto>> CreateManualAsync(CreateFlashSaleDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product == null)
            return ApiResponse<FlashSaleDto>.Fail("Khong tim thay san pham");

        // Check duplicate: each product can only have one flash sale per store
        var existing = await _context.FlashSales
            .FirstOrDefaultAsync(fs => fs.ProductId == dto.ProductId &&
                                       fs.StoreId == dto.StoreId);
        if (existing != null)
            return ApiResponse<FlashSaleDto>.Fail(
                $"San pham nay da co Flash Sale (ID: {existing.FlashSaleId}). Vui long xoa hoac tat Flash Sale cu truoc khi tao moi.");

        if (dto.DiscountPct <= 0 || dto.DiscountPct > 90)
            return ApiResponse<FlashSaleDto>.Fail(
                "Phan tram giam gia phai tu 1% den 90%");

        if (dto.StartTime >= dto.EndTime)
            return ApiResponse<FlashSaleDto>.Fail(
                "Thoi gian bat dau phai truoc thoi gian ket thuc");

        var flashSale = new FlashSale
        {
            ProductId = dto.ProductId,
            StoreId = dto.StoreId,
            DiscountPct = dto.DiscountPct,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            TriggeredBy = "MANUAL",
            IsActive = 'Y'
        };

        await _unitOfWork.FlashSales.AddAsync(flashSale);
        await _unitOfWork.SaveChangesAsync();

        // Reload voi navigation properties
        var result = await _context.FlashSales
            .Include(fs => fs.Product)
            .Include(fs => fs.Store)
            .FirstAsync(fs => fs.FlashSaleId == flashSale.FlashSaleId);

        var resultDto = _mapper.Map<FlashSaleDto>(result);
        return ApiResponse<FlashSaleDto>.Ok(resultDto, "Tao Flash Sale thanh cong");
    }

    public async Task<ApiResponse<bool>> DeactivateAsync(int flashSaleId)
    {
        var fs = await _unitOfWork.FlashSales.GetByIdAsync(flashSaleId);
        if (fs == null)
            return ApiResponse<bool>.Fail("Khong tim thay Flash Sale");

        fs.IsActive = 'N';
        _unitOfWork.FlashSales.Update(fs);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Tat Flash Sale thanh cong");
    }
        public async Task<ApiResponse<List<FlashSaleDto>>> GetAllAsync()
    {
        var items = await _context.FlashSales
            .Include(fs => fs.Product)
            .Include(fs => fs.Store)
            .OrderByDescending(fs => fs.StartTime)
            .ToListAsync();

        var dtos = _mapper.Map<List<FlashSaleDto>>(items);
        return ApiResponse<List<FlashSaleDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<bool>> ToggleAsync(int flashSaleId, bool activate)
    {
        var fs = await _unitOfWork.FlashSales.GetByIdAsync(flashSaleId);
        if (fs == null)
            return ApiResponse<bool>.Fail("Khong tim thay Flash Sale");

        fs.IsActive = activate ? 'Y' : 'N';
        _unitOfWork.FlashSales.Update(fs);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true,
            activate ? "Bat Flash Sale thanh cong" : "Tat Flash Sale thanh cong");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int flashSaleId)
    {
        var fs = await _unitOfWork.FlashSales.GetByIdAsync(flashSaleId);
        if (fs == null)
            return ApiResponse<bool>.Fail("Khong tim thay Flash Sale");

        _unitOfWork.FlashSales.Delete(fs);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Xoa Flash Sale thanh cong");
    }
}
