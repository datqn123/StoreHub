using System;
using Managament.Data;
using Managament.DTO.Request;
using Managament.DTO.Response;
using Managament.Mapping;
using Managament.Extensions;
using AutoMapper;
using Managament.Models.Entities.Store;
using Managament.Models.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Managament.Services.CRUD;

public class StoreService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpAccessor;

    public StoreService(ApplicationDbContext applicationDbContext, IMapper mapper, IHttpContextAccessor httpContextAccessor)
    {
        _dbContext = applicationDbContext;
        _mapper = mapper;
        _httpAccessor = httpContextAccessor;
    }

    // create new store
    public async Task<ApiResponse<StoreResponse>> CreateNewStore(StoreRequest request)
    {
        var user = _httpAccessor.HttpContext?.User;
        int? userId = user?.GetUserId();

        if (userId == 0 || userId == null)
        {
            throw new UnauthorizedAccessException("User not exist");
        }

        var currentUser = await _dbContext.userProfiles.FindAsync(userId.Value);
        if (currentUser == null) throw new UnauthorizedAccessException("User DB not found");

        var newStore = _mapper.Map<StoreDetail>(request);
        newStore.IsActive = true;
        newStore.CreatedAt = DateTime.UtcNow;

        newStore.StoreUsers.Add(new StoreUser
        {
            User = currentUser,
            Role = UserRole.Owner,
            IsActive = true
        });

        _dbContext.storeDetails.Add(newStore);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<StoreResponse>.Ok(_mapper.Map<StoreResponse>(newStore), "Create new store success", "1000");
    }

    // delete store
    public async Task<ApiResponse<string>> DeleteStore(int StoreId)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserId();
        if (userId == null || userId == 0)
        {
            throw new UnauthorizedAccessException("Bạn chưa đăng nhập.");
        }
        var store = await _dbContext.storeDetails.FindAsync(StoreId);
        if (store == null)
        {
            throw new KeyNotFoundException($"Không tìm thấy cửa hàng với ID = {StoreId}");
        }
        store.IsDeleted = true;
        store.DeletedAt = DateTime.UtcNow;

        _dbContext.storeDetails.Update(store);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<string>.Ok("1001", "Xoá cửa hàng thành công", "SUCCESS");
    }

    // update store
    public async Task<ApiResponse<StoreResponse>> UpdateStore(StoreRequest request, int StoreId)
    {
        var userId = _httpAccessor.HttpContext?.User?.GetUserIdOrThrow();
        var storeCurrent = await _dbContext.storeDetails.Include(s => s.StoreUsers).FirstOrDefaultAsync(s => s.Id == StoreId);
        if(storeCurrent == null)
        {
            throw new KeyNotFoundException("Store is not exist");
        }
        bool isOwner =  storeCurrent.StoreUsers.Any(u => u.UserId == userId && u.Role == UserRole.Owner);
        if(!isOwner)
        {
            throw new UnauthorizedAccessException("You not owner this store");
        }
        _mapper.Map(request, storeCurrent);
        _dbContext.storeDetails.Update(storeCurrent);
        await _dbContext.SaveChangesAsync();

        return ApiResponse<StoreResponse>.Ok(_mapper.Map<StoreResponse>(storeCurrent), "Cập nhật thành công", "SUCCESS");
    }

}
