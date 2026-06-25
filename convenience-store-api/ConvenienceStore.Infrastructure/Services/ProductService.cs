using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ConvenienceStore.Application.DTOs.Common;
using ConvenienceStore.Application.DTOs.Products;
using ConvenienceStore.Application.Interfaces;
using ConvenienceStore.Domain.Entities;
using ConvenienceStore.Domain.Interfaces;
using ConvenienceStore.Infrastructure.Data;

namespace ConvenienceStore.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly AppDbContext _context;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper, AppDbContext context)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    public async Task<ApiResponse<PagedResult<ProductDto>>> GetAllAsync(
        int page = 1, int pageSize = 20,
        int? categoryId = null, string? keyword = null,
        int? storeId = null)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrEmpty(keyword))
            query = query.Where(p => p.Name.Contains(keyword) || p.Sku.Contains(keyword));

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var dtos = _mapper.Map<List<ProductDto>>(items);

        if (storeId.HasValue)
        {
            var productIds = dtos.Select(d => d.ProductId).ToList();

            var inventories = await _context.Inventories
                .Where(i => i.StoreId == storeId.Value &&
                            productIds.Contains(i.ProductId))
                .ToListAsync();

            var flashSales = await _context.FlashSales
                .Where(fs => fs.IsActive == 'Y' &&
                             fs.StoreId == storeId.Value &&
                             productIds.Contains(fs.ProductId))
                .ToListAsync();

            foreach (var dto in dtos)
            {
                var inv = inventories.FirstOrDefault(i => i.ProductId == dto.ProductId);
                dto.InStock = inv != null && inv.Quantity > 0;

                var fs = flashSales.FirstOrDefault(f => f.ProductId == dto.ProductId);
                if (fs != null)
                {
                    dto.IsOnSale = true;
                    dto.DiscountPct = fs.DiscountPct;
                    dto.SalePrice = Math.Round(
                        dto.UnitPrice * (1 - fs.DiscountPct / 100), 0);
                }
            }
        }

        return ApiResponse<PagedResult<ProductDto>>.Ok(new PagedResult<ProductDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<ApiResponse<ProductDetailDto>> GetByIdAsync(int productId, int storeId)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive == 'Y');

        if (product == null)
            return ApiResponse<ProductDetailDto>.Fail("Khong tim thay san pham");

        var dto = _mapper.Map<ProductDetailDto>(product);

        var inv = await _context.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId && i.StoreId == storeId);
        dto.AvailableQty = inv?.Quantity ?? 0;
        dto.InStock = dto.AvailableQty > 0;

        var fs = await _context.FlashSales
            .FirstOrDefaultAsync(f =>
                f.ProductId == productId &&
                f.StoreId == storeId &&
                f.IsActive == 'Y');

        if (fs != null)
        {
            dto.IsOnSale = true;
            dto.DiscountPct = fs.DiscountPct;
            dto.SalePrice = Math.Round(
                dto.UnitPrice * (1 - fs.DiscountPct / 100), 0);
        }

        var related = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == product.CategoryId &&
                        p.ProductId != productId &&
                        p.IsActive == 'Y')
            .Take(6)
            .ToListAsync();
        dto.RelatedProducts = _mapper.Map<List<ProductDto>>(related);

        return ApiResponse<ProductDetailDto>.Ok(dto);
    }

    public async Task<ApiResponse<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var existing = await _context.Products
            .FirstOrDefaultAsync(p => p.Sku == dto.Sku);
        if (existing != null)
            return ApiResponse<ProductDto>.Fail("Ma SKU da ton tai");

        var product = _mapper.Map<Product>(dto);
        product.IsActive = 'Y';

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var created = await _context.Products
            .Include(p => p.Category)
            .FirstAsync(p => p.ProductId == product.ProductId);

        var result = _mapper.Map<ProductDto>(created);
        return ApiResponse<ProductDto>.Ok(result, "Tao san pham thanh cong");
    }

    public async Task<ApiResponse<ProductDto>> UpdateAsync(int productId, UpdateProductDto dto)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (product == null)
            return ApiResponse<ProductDto>.Fail("Khong tim thay san pham");

        if (dto.Name != null) product.Name = dto.Name;
        if (dto.CategoryId.HasValue) product.CategoryId = dto.CategoryId.Value;
        if (dto.UnitPrice.HasValue) product.UnitPrice = dto.UnitPrice.Value;
        if (dto.CostPrice.HasValue) product.CostPrice = dto.CostPrice.Value;
        if (dto.Unit != null) product.Unit = dto.Unit;
        if (dto.Description != null) product.Description = dto.Description;
        if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl;
        if (dto.IsActive.HasValue) product.IsActive = dto.IsActive.Value;

        await _context.SaveChangesAsync();

        var updated = await _context.Products
            .Include(p => p.Category)
            .FirstAsync(p => p.ProductId == productId);

        var result = _mapper.Map<ProductDto>(updated);
        return ApiResponse<ProductDto>.Ok(result, "Cap nhat san pham thanh cong");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
            return ApiResponse<bool>.Fail("Khong tim thay san pham");

        product.IsActive = 'N';
        await _context.SaveChangesAsync();

        return ApiResponse<bool>.Ok(true, "Xoa san pham thanh cong");
    }

    public async Task<ApiResponse<List<ProductDto>>> GetByCategoryAsync(
        int categoryId, int storeId)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId && p.IsActive == 'Y')
            .ToListAsync();

        var dtos = _mapper.Map<List<ProductDto>>(products);
        return ApiResponse<List<ProductDto>>.Ok(dtos);
    }
}
