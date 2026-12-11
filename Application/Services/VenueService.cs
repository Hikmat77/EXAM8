using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using System.Net;

namespace Application.Services;

public class VenueService(IVenueRepository venueRepository, IMemoryCache memoryCache) : IVenueService
{
    private readonly IMemoryCache _cache = memoryCache;
    private IVenueRepository repository = venueRepository;

    public async Task<ApiResponse<VenueDto>> CreateAsync(VenueCreateDto dto)
    {
        var venue = new Venue()
        {
            Name = dto.Name,
            Address = dto.Address,
            City = dto.City,
            Capacity = dto.Capacity
        };
        var res = await repository.AddAsync(venue);
        _cache.Remove(CacheKeys.Version);
        var result = new VenueDto()
        {
            Id = res.Id,
            Name = res.Name,
            Address = res.Address,
            City = res.City,
            Capacity = res.Capacity
        };
        return new ApiResponse<VenueDto>(HttpStatusCode.Created, "Venue created.", result);
    }

    public async Task<ApiResponse<PagedResult<VenueDto>>> GetAllAsync(VenueFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"venue:getall:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var venues = await repository.GetAllAsync(filter);
            var result = venues.Items.Select(x => new VenueDto()
            {
                Id = x.Id,
                Name = x.Name,
                Address = x.Address,
                City = x.City,
                Capacity = x.Capacity
            }).ToList();
            var data = new PagedResult<VenueDto>
            {
                Items = result,
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = venues.TotalCount,
                TotalPages = (int)Math.Ceiling(venues.TotalCount / (double)filter.PageSize)
            };
            return new ApiResponse<PagedResult<VenueDto>>(HttpStatusCode.OK, "List of venues.", data);
        }))!;
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var venue = await repository.GetWithEventsAsync(id);
        if (venue == null)
        {
            return new ApiResponse<string>(HttpStatusCode.NotFound, "Venue not found.");
        }
        if (venue.Events.Count != 0)
        {
            return new ApiResponse<string>(HttpStatusCode.Conflict, "Venue has events.");
        }
        await repository.DeleteAsync(venue);
        _cache.Remove(CacheKeys.Version);
        return new ApiResponse<string>(HttpStatusCode.OK, "Venue deleted.", "Venue deleted.");
    }
}
