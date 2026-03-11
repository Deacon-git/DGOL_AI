using DGOL.API.DTOs.Common;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGOL.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryRepository _repo;

    public InventoryController(IInventoryRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<PagedResult<InventoryItem>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null)
        => Ok(await _repo.GetAllAsync(page, pageSize, status));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InventoryItem>> GetById(int id)
    {
        var item = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Articolo {id} non trovato.");
        return Ok(item);
    }

    [HttpGet("by-plate/{plate}")]
    public async Task<ActionResult<IEnumerable<InventoryItem>>> GetByPlate(string plate)
        => Ok(await _repo.GetByLicensePlateAsync(plate));

    [HttpPost]
    public async Task<ActionResult<InventoryItem>> Create([FromBody] InventoryItem item)
    {
        item.Id = await _repo.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPatch("{id:int}/pickup")]
    public async Task<IActionResult> MarkPickedUp(int id)
    {
        var item = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Articolo {id} non trovato.");
        item.Status = "Ritirato";
        item.PickedUpAt = DateTime.UtcNow;
        await _repo.UpdateAsync(item);
        return NoContent();
    }
}
