using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IVenueService
{
    Task<ApiResponse<VenueDto>> CreateAsync(VenueCreateDto dto);
    Task<ApiResponse<PagedResult<VenueDto>>> GetAllAsync(VenueFilter filter);
    Task<ApiResponse<string>> DeleteAsync(int id);
}