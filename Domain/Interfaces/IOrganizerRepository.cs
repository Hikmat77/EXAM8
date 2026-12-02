using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IOrganizerRepository
{
    Task<Organizer> AddAsync(Organizer organizer);
    Task<(List<Organizer> Items, int TotalCount)> GetAllAsync(OrganizerFilter filter);
    Task<Organizer?> GetAsync(int id);
    Task<List<Event>> GetEventsAsync(int organizerId);
}