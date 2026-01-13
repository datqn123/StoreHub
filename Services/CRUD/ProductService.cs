using System;
using AutoMapper;
using Managament.Data;
using Managament.DTO.Request;
using Managament.Extensions;
using Managament.DTO.Response;
using Managament.Models.Entities.Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Managament.Models.Entities.User;

namespace Managament.Services.CRUD;

public class ProductService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpAccessor;

    public ProductService(ApplicationDbContext applicationDbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor)
    {
        _dbContext = applicationDbContext;
        _mapper = mapper;
        _httpAccessor = httpContextAccessor;
    }

    // creat new product
    public async Task<ApiResponse<ProductResponse>> createProduct(ProductRequest request)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserIdOrThrow();
        var storeUser = await _dbContext.storeUsers.FirstOrDefaultAsync(x => x.StoreId == request.StoreId && x.UserId == userId);

        if (storeUser == null)
        {
            throw new UnauthorizedAccessException("Bạn không thuộc cửa hàng này");
        }

        if (storeUser.IsDeleted)
        {
            throw new UnauthorizedAccessException("Tài khoản của bạn tại cửa hàng này đã bị xoá.");
        }

        if (!storeUser.IsActive)
        {
            throw new UnauthorizedAccessException("Tài khoản của bạn đang bị khoá, vui lòng liên hệ chủ cửa hàng.");
        }

    }
}
