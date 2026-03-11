using DGOL.API.DTOs.Common;
using DGOL.API.Models;

namespace DGOL.API.Repositories.Interfaces;

public interface ITireRepository
{
    Task<Tire?> GetByIdAsync(int id);
    Task<PagedResult<Tire>> GetAllAsync(int page, int pageSize, string? season = null, string? brand = null);
    Task<int> CreateAsync(Tire tire);
    Task UpdateAsync(Tire tire);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Tire>> SearchAsync(string query);
}
