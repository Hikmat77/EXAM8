using Domain.Entities;
using Domain.Interfaces;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class OrganizerRepository(ApplicationDbContext appDbContext) : IOrganizerRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<Organizer> AddAsync(Organizer organizer)
    {
        await _context.Organizers.AddAsync(organizer);
        await _context.SaveChangesAsync();
        return organizer;
    }

    public async Task<(List<Organizer> Items, int TotalCount)> GetAllAsync(OrganizerFilter filter)
    {
        var query = _context.Organizers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter.CompanyName))
        {
            var companyName = filter.CompanyName.Trim();
            query = query.Where(x => EF.Functions.ILike(x.CompanyName, $"%{companyName}%"));
        }
        if (!string.IsNullOrWhiteSpace(filter.ContactEmail))
        {
            var contactEmail = filter.ContactEmail.Trim();
            query = query.Where(x => EF.Functions.ILike(x.ContactEmail, $"%{contactEmail}%"));
        }

        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.Id)
            .Skip(filter.Skip)
            .Take(filter.PageSize)
            .ToListAsync();
        return (items, totalCount);
    }

    public async Task<Organizer?> GetAsync(int id)
    {
        return await _context.Organizers.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Event>> GetEventsAsync(int organizerId)
    {
        return await _context.Events
            .AsNoTracking()
            .Include(x => x.Venue)
            .Include(x => x.TicketTypes)
            .Where(x => x.OrganizerId == organizerId)
            .ToListAsync();
    }
}
