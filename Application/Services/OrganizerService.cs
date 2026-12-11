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

public class OrganizerService(IOrganizerRepository organizerRepository, IMemoryCache memoryCache) : IOrganizerService
{
    private readonly IMemoryCache _cache = memoryCache;
    private IOrganizerRepository repository = organizerRepository;

    public async Task<ApiResponse<OrganizerDto>> CreateAsync(OrganizerCreateDto dto)
    {
        var organizer = new Organizer()
        {
            CompanyName = dto.CompanyName,
            ContactEmail = dto.ContactEmail,
            Phone = dto.Phone
        };
        var res = await repository.AddAsync(organizer);
        _cache.Remove(CacheKeys.Version);
        var result = new OrganizerDto()
        {
            Id = res.Id,
            CompanyName = res.CompanyName,
            ContactEmail = res.ContactEmail,
            Phone = res.Phone
        };
        return new ApiResponse<OrganizerDto>(HttpStatusCode.Created, "Organizer created.", result);
    }

    public async Task<ApiResponse<PagedResult<OrganizerDto>>> GetAllAsync(OrganizerFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"organizer:getall:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var organizers = await repository.GetAllAsync(filter);
            var result = organizers.Items.Select(x => new OrganizerDto()
            {
                Id = x.Id,
                CompanyName = x.CompanyName,
                ContactEmail = x.ContactEmail,
                Phone = x.Phone
            }).ToList();
            var data = new PagedResult<OrganizerDto>
            {
                Items = result,
                Page = filter.Page,
                PageSize = filter.PageSize,
                TotalCount = organizers.TotalCount,
                TotalPages = (int)Math.Ceiling(organizers.TotalCount / (double)filter.PageSize)
            };
            return new ApiResponse<PagedResult<OrganizerDto>>(HttpStatusCode.OK, "List of organizers.", data);
        }))!;
    }

    public async Task<ApiResponse<List<EventDto>>> GetEventsAsync(int organizerId)
    {
        var organizer = await repository.GetAsync(organizerId);
        if (organizer == null)
        {
            return new ApiResponse<List<EventDto>>(HttpStatusCode.NotFound, "Organizer not found.");
        }
        var events = await repository.GetEventsAsync(organizerId);
        var result = events.Select(x => new EventDto()
        {
            Id = x.Id,
            Title = x.Title,
            StartDate = x.StartDate,
            City = x.Venue.City,
            Status = x.Status,
            MinPrice = x.TicketTypes.Count == 0 ? null : x.TicketTypes.Min(t => (decimal?)t.Price)
        }).ToList();
        return new ApiResponse<List<EventDto>>(HttpStatusCode.OK, "Organizer events.", result);
    }
}
