using Asp.Versioning;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace WebApi.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Authorize]
[Route("api/v{version:apiVersion}/attendees")]
public class AttendeesController(
    IAttendeeService attendeeService,
    ILogger<AttendeesController> logger) : ControllerBase
{
    private IAttendeeService service = attendeeService;
    private ILogger<AttendeesController> _logger = logger;

    [HttpPost]
    public async Task<ApiResponse<AttendeeDto>> Create(AttendeeCreateDto dto)
    {
        _logger.LogInformation("POST attendees {date}", DateTime.Now);
        if (!User.IsInRole("Admin") &&
            !string.Equals(User.Identity?.Name, dto.Email.Trim(), StringComparison.OrdinalIgnoreCase))
            return new ApiResponse<AttendeeDto>(HttpStatusCode.Forbidden, "Attendee email must match the authenticated account.");
        return await service.CreateAsync(dto);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<PagedResult<AttendeeDto>>> GetAll(
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10)
    {
        _logger.LogInformation("GET attendees?page={page}&pageSize={pageSize} {date}", page, pageSize, DateTime.Now);
        return await service.GetPagedAsync(page, pageSize);
    }

    [HttpPut("{id:int}/profile")]
    public async Task<ApiResponse<AttendeeDto>> UpdateProfile(int id, AttendeeProfileDto dto)
    {
        _logger.LogInformation("PUT attendees/{id}/profile {date}", id, DateTime.Now);
        if (!await CanAccessAttendeeAsync(id))
            return new ApiResponse<AttendeeDto>(HttpStatusCode.Forbidden, "Attendee access denied.");
        return await service.UpdateProfileAsync(id, dto);
    }

    [HttpGet("{id:int}/orders")]
    public async Task<ApiResponse<PagedResult<OrderDto>>> GetOrders(
        int id,
        [FromQuery, Range(1, int.MaxValue)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10)
    {
        _logger.LogInformation("GET attendees/{id}/orders?page={page}&pageSize={pageSize} {date}", id, page, pageSize, DateTime.Now);
        if (!await CanAccessAttendeeAsync(id))
            return new ApiResponse<PagedResult<OrderDto>>(HttpStatusCode.Forbidden, "Attendee access denied.");
        return await service.GetOrdersAsync(id, page, pageSize);
    }

    [HttpGet("{id:int}/tickets")]
    public async Task<ApiResponse<List<TicketDto>>> GetTickets(int id)
    {
        _logger.LogInformation("GET attendees/{id}/tickets {date}", id, DateTime.Now);
        if (!await CanAccessAttendeeAsync(id))
            return new ApiResponse<List<TicketDto>>(HttpStatusCode.Forbidden, "Attendee access denied.");
        return await service.GetTicketsAsync(id);
    }

    private Task<bool> CanAccessAttendeeAsync(int id)
    {
        if (User.IsInRole("Admin"))
            return Task.FromResult(true);
        var email = User.Identity?.Name;
        return email is null ? Task.FromResult(false) : service.OwnsAsync(id, email);
    }
}
