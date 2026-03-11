using DGOL.API.DTOs.Common;
using DGOL.API.Models;

namespace DGOL.API.Repositories.Interfaces;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(int id);
    Task<PagedResult<Invoice>> GetAllAsync(int page, int pageSize, string? status = null);
    Task<int> CreateAsync(Invoice invoice);
    Task UpdateStatusAsync(int id, string status, DateTime? paidAt = null);
    Task<string> GenerateInvoiceNumberAsync(int year);
}
