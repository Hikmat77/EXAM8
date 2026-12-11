using Asp.Versioning;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Authorize]
[Route("api/v{version:apiVersion}/venues")]
public class VenuesController(
    IVenueService venueService,
    ILogger<VenuesController> logger) : ControllerBase
{
    private IVenueService service = venueService;
    private ILogger<VenuesController> _logger = logger;

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<VenueDto>> Create(VenueCreateDto dto)
    {
        _logger.LogInformation("POST venues {date}", DateTime.Now);
        return await service.CreateAsync(dto);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse<PagedResult<VenueDto>>> GetAll([FromQuery] VenueFilter filter)
    {
        _logger.LogInformation("GET venues page={page} pageSize={pageSize} {date}", filter.Page, filter.PageSize, DateTime.Now);
        return await service.GetAllAsync(filter);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> Delete(int id)
    {
        _logger.LogInformation("DELETE venues/{id} {date}", id, DateTime.Now);
        return await service.DeleteAsync(id);
    }
}
