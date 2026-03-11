using DGOL.API.DTOs.Common;
using DGOL.API.Models;

namespace DGOL.API.Repositories.Interfaces;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetByIdAsync(int id);
    Task<PagedResult<InventoryItem>> GetAllAsync(int page, int pageSize, string? status = null);
    Task<IEnumerable<InventoryItem>> GetByLicensePlateAsync(string licensePlate);
    Task<int> CreateAsync(InventoryItem item);
    Task UpdateAsync(InventoryItem item);
}
