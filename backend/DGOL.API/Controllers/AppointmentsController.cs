using System.Security.Claims;
using DGOL.API.DTOs.Appointments;
using DGOL.API.DTOs.Common;
using DGOL.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGOL.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointments;

    public AppointmentsController(IAppointmentService appointments) => _appointments = appointments;

    [HttpGet]
    public async Task<ActionResult<PagedResult<AppointmentResponseDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] string? status = null)
        => Ok(await _appointments.GetAllAsync(page, pageSize, from, to, status));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentResponseDto>> GetById(int id)
        => Ok(await _appointments.GetByIdAsync(id));

    [HttpGet("by-date")]
    public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetByDate([FromQuery] DateTime date)
        => Ok(await _appointments.GetByDateAsync(date));

    [HttpPost]
    public async Task<ActionResult<AppointmentResponseDto>> Create([FromBody] CreateAppointmentDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _appointments.CreateAsync(dto, userId);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<AppointmentResponseDto>> UpdateStatus(int id, [FromBody] UpdateAppointmentStatusDto dto)
        => Ok(await _appointments.UpdateStatusAsync(id, dto.Status));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _appointments.DeleteAsync(id);
        return NoContent();
    }
}
