using Asp.Versioning;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace WebApi.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Authorize]
[Route("api/v{version:apiVersion}/orders")]
public class OrdersController(
    IOrderService orderService,
    IAttendeeService attendeeService,
    ILogger<OrdersController> logger) : ControllerBase
{
    private IOrderService service = orderService;
    private ILogger<OrdersController> _logger = logger;

    [HttpPost]
    public async Task<ApiResponse<OrderDto>> Create(CreateOrderDto dto)
    {
        _logger.LogInformation("POST orders {date}", DateTime.Now);
        if (!User.IsInRole("Admin"))
        {
            var email = User.Identity?.Name;
            if (email is null || !await attendeeService.OwnsAsync(dto.AttendeeId, email))
                return new ApiResponse<OrderDto>(HttpStatusCode.Forbidden, "Attendee access denied.");
        }
        return await service.CreateAsync(dto);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<OrderDto>> Get(int id)
    {
        _logger.LogInformation("GET orders/{id} {date}", id, DateTime.Now);
        if (!await CanAccessOrderAsync(id))
            return new ApiResponse<OrderDto>(HttpStatusCode.Forbidden, "Order access denied.");
        return await service.GetAsync(id);
    }

    [HttpPost("{id:int}/pay")]
    public async Task<ApiResponse<string>> Pay(int id)
    {
        _logger.LogInformation("POST orders/{id}/pay {date}", id, DateTime.Now);
        if (!await CanAccessOrderAsync(id))
            return new ApiResponse<string>(HttpStatusCode.Forbidden, "Order access denied.");
        return await service.PayAsync(id);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ApiResponse<string>> Cancel(int id)
    {
        _logger.LogInformation("POST orders/{id}/cancel {date}", id, DateTime.Now);
        if (!await CanAccessOrderAsync(id))
            return new ApiResponse<string>(HttpStatusCode.Forbidden, "Order access denied.");
        return await service.CancelAsync(id);
    }

    private Task<bool> CanAccessOrderAsync(int id)
    {
        if (User.IsInRole("Admin"))
            return Task.FromResult(true);
        var email = User.Identity?.Name;
        return email is null ? Task.FromResult(false) : service.OwnsAsync(id, email);
    }
}
