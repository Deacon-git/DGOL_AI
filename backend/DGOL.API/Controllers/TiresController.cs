using DGOL.API.DTOs.Common;
using DGOL.API.DTOs.Tires;
using DGOL.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGOL.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TiresController : ControllerBase
{
    private readonly ITireService _tires;

    public TiresController(ITireService tires) => _tires = tires;

    [HttpGet]
    public async Task<ActionResult<PagedResult<TireResponseDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? season = null,
        [FromQuery] string? brand = null)
        => Ok(await _tires.GetAllAsync(page, pageSize, season, brand));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TireResponseDto>> GetById(int id)
        => Ok(await _tires.GetByIdAsync(id));

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<TireResponseDto>>> Search([FromQuery] string q)
        => Ok(await _tires.SearchAsync(q));

    [HttpPost]
    public async Task<ActionResult<TireResponseDto>> Create([FromBody] CreateTireDto dto)
    {
        var result = await _tires.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TireResponseDto>> Update(int id, [FromBody] UpdateTireDto dto)
        => Ok(await _tires.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _tires.DeleteAsync(id);
        return NoContent();
    }
}
