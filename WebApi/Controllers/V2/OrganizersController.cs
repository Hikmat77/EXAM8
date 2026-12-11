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
[Route("api/v{version:apiVersion}/organizers")]
public class OrganizersController(
    IOrganizerService organizerService,
    ILogger<OrganizersController> logger) : ControllerBase
{
    private IOrganizerService service = organizerService;
    private ILogger<OrganizersController> _logger = logger;

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<OrganizerDto>> Create(OrganizerCreateDto dto)
    {
        _logger.LogInformation("POST organizers {date}", DateTime.Now);
        return await service.CreateAsync(dto);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ApiResponse<PagedResult<OrganizerDto>>> GetAll([FromQuery] OrganizerFilter filter)
    {
        _logger.LogInformation("GET organizers page={page} pageSize={pageSize} {date}", filter.Page, filter.PageSize, DateTime.Now);
        return await service.GetAllAsync(filter);
    }

    [HttpGet("{id:int}/events")]
    [AllowAnonymous]
    public async Task<ApiResponse<List<EventDto>>> GetEvents(int id)
    {
        _logger.LogInformation("GET organizers/{id}/events {date}", id, DateTime.Now);
        return await service.GetEventsAsync(id);
    }
}
