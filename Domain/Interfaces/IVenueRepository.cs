using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IVenueRepository
{
    Task<Venue> AddAsync(Venue venue);
    Task<(List<Venue> Items, int TotalCount)> GetAllAsync(VenueFilter filter);
    Task<Venue?> GetWithEventsAsync(int id);
    Task DeleteAsync(Venue venue);
}