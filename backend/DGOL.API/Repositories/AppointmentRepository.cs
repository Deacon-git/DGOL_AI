using Dapper;
using DGOL.API.DTOs.Common;
using DGOL.API.Infrastructure;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;

namespace DGOL.API.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly IDbConnectionFactory _db;

    public AppointmentRepository(IDbConnectionFactory db) => _db = db;

    public async Task<Appointment?> GetByIdAsync(int id)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Appointment>(
            "SELECT * FROM Appointments WHERE Id = @Id", new { Id = id });
    }

    public async Task<PagedResult<Appointment>> GetAllAsync(int page, int pageSize, DateTime? from = null, DateTime? to = null, string? status = null)
    {
        using var conn = _db.CreateConnection();
        var where = "WHERE 1=1";
        var p = new DynamicParameters();

        if (from.HasValue) { where += " AND ScheduledAt >= @From"; p.Add("From", from); }
        if (to.HasValue)   { where += " AND ScheduledAt <= @To";   p.Add("To", to); }
        if (!string.IsNullOrEmpty(status)) { where += " AND Status = @Status"; p.Add("Status", status); }

        p.Add("Offset", (page - 1) * pageSize);
        p.Add("PageSize", pageSize);

        var total = await conn.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM Appointments {where}", p);
        var items = await conn.QueryAsync<Appointment>($"""
            SELECT * FROM Appointments {where}
            ORDER BY ScheduledAt
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
            """, p);

        return new PagedResult<Appointment> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<IEnumerable<Appointment>> GetByDateAsync(DateTime date)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<Appointment>("""
            SELECT * FROM Appointments
            WHERE CAST(ScheduledAt AS DATE) = CAST(@Date AS DATE)
            ORDER BY ScheduledAt
            """, new { Date = date });
    }

    public async Task<int> CreateAsync(Appointment appointment)
    {
        using var conn = _db.CreateConnection();
        const string sql = """
            INSERT INTO Appointments (UserId, CustomerName, CustomerPhone, LicensePlate, VehicleModel,
                ScheduledAt, ServiceType, Status, Notes, CreatedAt, UpdatedAt)
            OUTPUT INSERTED.Id
            VALUES (@UserId, @CustomerName, @CustomerPhone, @LicensePlate, @VehicleModel,
                @ScheduledAt, @ServiceType, @Status, @Notes, @CreatedAt, @UpdatedAt)
            """;
        appointment.CreatedAt = DateTime.UtcNow;
        appointment.UpdatedAt = DateTime.UtcNow;
        return await conn.ExecuteScalarAsync<int>(sql, appointment);
    }

    public async Task UpdateAsync(Appointment appointment)
    {
        using var conn = _db.CreateConnection();
        appointment.UpdatedAt = DateTime.UtcNow;
        await conn.ExecuteAsync("""
            UPDATE Appointments
            SET CustomerName=@CustomerName, CustomerPhone=@CustomerPhone, LicensePlate=@LicensePlate,
                VehicleModel=@VehicleModel, ScheduledAt=@ScheduledAt, ServiceType=@ServiceType,
                Status=@Status, Notes=@Notes, UpdatedAt=@UpdatedAt
            WHERE Id=@Id
            """, appointment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = _db.CreateConnection();
        var rows = await conn.ExecuteAsync("DELETE FROM Appointments WHERE Id=@Id", new { Id = id });
        return rows > 0;
    }
}
