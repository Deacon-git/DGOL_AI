using DGOL.API.DTOs.Common;
using DGOL.API.Models;

namespace DGOL.API.Repositories.Interfaces;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(int id);
    Task<PagedResult<Appointment>> GetAllAsync(int page, int pageSize, DateTime? from = null, DateTime? to = null, string? status = null);
    Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date);
    Task<int> CreateAsync(Appointment appointment);
    Task UpdateAsync(Appointment appointment);
    Task<bool> DeleteAsync(int id);
}
