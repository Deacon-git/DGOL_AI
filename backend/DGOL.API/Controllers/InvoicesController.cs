using System.Security.Claims;
using DGOL.API.DTOs.Common;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGOL.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceRepository _repo;

    public InvoicesController(IInvoiceRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<PagedResult<Invoice>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null)
        => Ok(await _repo.GetAllAsync(page, pageSize, status));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Invoice>> GetById(int id)
    {
        var invoice = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Fattura {id} non trovata.");
        return Ok(invoice);
    }

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create([FromBody] Invoice invoice)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        invoice.UserId = userId;
        invoice.InvoiceNumber = await _repo.GenerateInvoiceNumberAsync(DateTime.UtcNow.Year);
        invoice.Id = await _repo.CreateAsync(invoice);
        return CreatedAtAction(nameof(GetById), new { id = invoice.Id }, invoice);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateInvoiceStatusRequest request)
    {
        DateTime? paidAt = request.Status == "Pagata" ? DateTime.UtcNow : null;
        await _repo.UpdateStatusAsync(id, request.Status, paidAt);
        return NoContent();
    }
}

public record UpdateInvoiceStatusRequest(string Status);
