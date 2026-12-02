using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IOrganizerService
{
    Task<ApiResponse<OrganizerDto>> CreateAsync(OrganizerCreateDto dto);
    Task<ApiResponse<PagedResult<OrganizerDto>>> GetAllAsync(OrganizerFilter filter);
    Task<ApiResponse<List<EventDto>>> GetEventsAsync(int organizerId);
}