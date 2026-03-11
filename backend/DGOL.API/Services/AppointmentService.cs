using DGOL.API.DTOs.Appointments;
using DGOL.API.DTOs.Common;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;

namespace DGOL.API.Services;

public interface IAppointmentService
{
    Task<PagedResult<AppointmentResponseDto>> GetAllAsync(int page, int pageSize, DateTime? from, DateTime? to, string? status);
    Task<AppointmentResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<AppointmentResponseDto>> GetByDateAsync(DateTime date);
    Task<AppointmentResponseDto> CreateAsync(CreateAppointmentDto dto, int userId);
    Task<AppointmentResponseDto> UpdateStatusAsync(int id, string status);
    Task DeleteAsync(int id);
}

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _repo;

    public AppointmentService(IAppointmentRepository repo) => _repo = repo;

    public async Task<PagedResult<AppointmentResponseDto>> GetAllAsync(int page, int pageSize, DateTime? from, DateTime? to, string? status)
    {
        var result = await _repo.GetAllAsync(page, pageSize, from, to, status);
        return new PagedResult<AppointmentResponseDto>
        {
            Items = result.Items.Select(ToDto),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<AppointmentResponseDto> GetByIdAsync(int id)
    {
        var a = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Appuntamento {id} non trovato.");
        return ToDto(a);
    }

    public async Task<IEnumerable<AppointmentResponseDto>> GetByDateAsync(DateTime date)
    {
        var items = await _repo.GetByDateAsync(date);
        return items.Select(ToDto);
    }

    public async Task<AppointmentResponseDto> CreateAsync(CreateAppointmentDto dto, int userId)
    {
        var appointment = new Appointment
        {
            UserId = userId,
            CustomerName = dto.CustomerName,
            CustomerPhone = dto.CustomerPhone,
            LicensePlate = dto.LicensePlate,
            VehicleModel = dto.VehicleModel,
            ScheduledAt = dto.ScheduledAt,
            ServiceType = dto.ServiceType,
            Notes = dto.Notes,
            Status = "Programmato"
        };
        appointment.Id = await _repo.CreateAsync(appointment);
        return ToDto(appointment);
    }

    public async Task<AppointmentResponseDto> UpdateStatusAsync(int id, string status)
    {
        var appointment = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Appuntamento {id} non trovato.");
        appointment.Status = status;
        await _repo.UpdateAsync(appointment);
        return ToDto(appointment);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repo.DeleteAsync(id);
        if (!deleted) throw new KeyNotFoundException($"Appuntamento {id} non trovato.");
    }

    private static AppointmentResponseDto ToDto(Appointment a) => new(
        a.Id, a.CustomerName, a.CustomerPhone, a.LicensePlate,
        a.VehicleModel, a.ScheduledAt, a.ServiceType, a.Status, a.Notes);
}
