using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;
using System.Net;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepository, IMemoryCache memoryCache) : ICategoryService
{
    private readonly IMemoryCache _cache = memoryCache;
    private ICategoryRepository repository = categoryRepository;

    public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync()
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"category:getall:{version}";

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var categories = await repository.GetAllAsync();
            var result = categories.Select(x => new CategoryDto()
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();
            return new ApiResponse<List<CategoryDto>>(HttpStatusCode.OK, "List of categories.", result);
        }))!;
    }
}