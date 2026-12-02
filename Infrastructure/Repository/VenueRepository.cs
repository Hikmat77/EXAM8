using Domain.Entities;
using Domain.Interfaces;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class VenueRepository(ApplicationDbContext appDbContext) : IVenueRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<Venue> AddAsync(Venue venue)
    {
        await _context.Venues.AddAsync(venue);
        await _context.SaveChangesAsync();
        return venue;
    }

    public async Task<(List<Venue> Items, int TotalCount)> GetAllAsync(VenueFilter filter)
    {
        var query = _context.Venues.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Name, $"%{name}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.City))
        {
            var city = filter.City.Trim();
            query = query.Where(x => EF.Functions.ILike(x.City, $"%{city}%"));
        }

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.Id)
            .Skip(filter.Skip)
            .Take(filter.PageSize)
            .ToListAsync();
        return (items, totalCount);
    }

    public async Task<Venue?> GetWithEventsAsync(int id)
    {
        return await _context.Venues
            .IgnoreQueryFilters()
            .Include(x => x.Events)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task DeleteAsync(Venue venue)
    {
        _context.Venues.Remove(venue);
        await _context.SaveChangesAsync();
    }
}