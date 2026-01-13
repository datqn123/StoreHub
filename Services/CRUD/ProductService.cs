using System;
using AutoMapper;
using Managament.Data;
using Managament.DTO.Request;
using Managament.Extensions;
using Managament.DTO.Response;
using Managament.Models.Entities.Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Managament.Models.Entities.User;
using Managament.Models.Entities.Inventory;

namespace Managament.Services.CRUD;

public class ProductService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpAccessor;

    public ProductService(ApplicationDbContext dbContext, IMapper mapper, IHttpContextAccessor httpAccessor)
    {
        _dbContext = dbContext;
        _mapper = mapper;
        _httpAccessor = httpAccessor;
    }

    // create new product
    public async Task<ApiResponse<ProductResponse>> CreateProduct(ProductRequest request)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserIdOrThrow();
        await EnsureStorePermission(userId.Value, request.StoreId);

        string normalizedSku = request.Sku.Trim().ToUpper();
        bool isSkuExist = await _dbContext.products
            .AnyAsync(p => p.StoreId == request.StoreId && p.Sku == normalizedSku && !p.IsDeleted);

        if (isSkuExist) throw new ArgumentException($"Mã SKU '{request.Sku}' đã tồn tại.");

        ValidateProductPrice(request.Type, request.SellingPrice);

        var newProduct = _mapper.Map<Product>(request);
        newProduct.Sku = normalizedSku;
        newProduct.StoreId = request.StoreId;

        _dbContext.products.Add(newProduct);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<ProductResponse>.Ok(_mapper.Map<ProductResponse>(newProduct), "Tạo sản phẩm thành công", "1000");
    }

    // update 
    public async Task<ApiResponse<ProductResponse>> UpdateProduct(int productId, ProductRequest request)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserIdOrThrow();

        var product = await _dbContext.products.FindAsync(productId);
        if (product == null || product.IsDeleted)
            throw new KeyNotFoundException("Không tìm thấy sản phẩm.");

        if (product.StoreId != request.StoreId)
            throw new ArgumentException("Không được phép đổi sản phẩm sang cửa hàng khác.");

        await EnsureStorePermission(userId.Value, product.StoreId);

        string normalizedSku = request.Sku.Trim().ToUpper();
        bool isDuplicate = await _dbContext.products
            .AnyAsync(p => p.StoreId == product.StoreId && p.Sku == normalizedSku && p.Id != productId && !p.IsDeleted);

        if (isDuplicate) throw new ArgumentException($"Mã SKU '{request.Sku}' bị trùng với sản phẩm khác.");

        ValidateProductPrice(request.Type, request.SellingPrice);

        _mapper.Map(request, product);
        product.Sku = normalizedSku;
        product.UpdatedAt = DateTime.UtcNow;

        _dbContext.products.Update(product);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<ProductResponse>.Ok(_mapper.Map<ProductResponse>(product), "Cập nhật thành công", "1000");
    }

    // delete
    public async Task<ApiResponse<string>> DeleteProduct(int productId)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserIdOrThrow();

        var product = await _dbContext.products.FindAsync(productId);
        if (product == null || product.IsDeleted)
            throw new KeyNotFoundException("Không tìm thấy sản phẩm.");

        await EnsureStorePermission(userId.Value, product.StoreId);

        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;

        _dbContext.products.Update(product);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<string>.Ok(null, "Xoá sản phẩm thành công", "1000");
    }

    // get by id
    public async Task<ApiResponse<ProductResponse>> GetProductById(int productId)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserIdOrThrow();

        var product = await _dbContext.products.FindAsync(productId);
        if (product == null || product.IsDeleted)
            throw new KeyNotFoundException("Không tìm thấy sản phẩm.");

        // check xem user có phải của cửa hàng này không mới lấy id được
        await EnsureStorePermission(userId.Value, product.StoreId);

        return ApiResponse<ProductResponse>.Ok(_mapper.Map<ProductResponse>(product), "Lấy dữ liệu thành công", "1000");
    }

    // get list product
    public async Task<ApiResponse<List<ProductResponse>>> GetProductsByStore(int storeId)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserIdOrThrow();

        await EnsureStorePermission(userId.Value, storeId);


        var list = await _dbContext.products
            .Where(p => p.StoreId == storeId && !p.IsDeleted)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return ApiResponse<List<ProductResponse>>.Ok(_mapper.Map<List<ProductResponse>>(list), "Lấy danh sách thành công", "1000");
    }

    // HELPER
    private async Task EnsureStorePermission(int userId, int storeId)
    {
        var storeUser = await _dbContext.storeUsers
            .FirstOrDefaultAsync(su => su.StoreId == storeId && su.UserId == userId);

        storeUser.EnsureValid();
    }

    // Hàm validate giá bán
    private void ValidateProductPrice(ProductType type, decimal? price)
    {
        if (type == ProductType.PRODUCT && price == null)
            throw new ArgumentException("Thành phẩm bắt buộc phải có giá bán.");
    }
}
