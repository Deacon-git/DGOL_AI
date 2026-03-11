using Dapper;
using DGOL.API.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DGOL.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StatsController : ControllerBase
{
    private readonly IDbConnectionFactory _db;

    public StatsController(IDbConnectionFactory db) => _db = db;

    /// <summary>Statistiche dashboard: contatori principali</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        using var conn = _db.CreateConnection();

        var stats = new
        {
            TotalTires = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Tires WHERE IsActive=1"),
            TotalStock = await conn.ExecuteScalarAsync<int>("SELECT ISNULL(SUM(StockQuantity),0) FROM Tires WHERE IsActive=1"),
            AppointmentsToday = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Appointments WHERE CAST(ScheduledAt AS DATE)=CAST(GETUTCDATE() AS DATE)"),
            AppointmentsThisMonth = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Appointments WHERE MONTH(ScheduledAt)=MONTH(GETUTCDATE()) AND YEAR(ScheduledAt)=YEAR(GETUTCDATE())"),
            ItemsInDeposit = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM InventoryItems WHERE Status='InDeposito'"),
            InvoicesThisMonth = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM Invoices WHERE MONTH(IssuedAt)=MONTH(GETUTCDATE()) AND YEAR(IssuedAt)=YEAR(GETUTCDATE())"),
            RevenueThisMonth = await conn.ExecuteScalarAsync<decimal>(
                "SELECT ISNULL(SUM(Total),0) FROM Invoices WHERE Status='Pagata' AND MONTH(IssuedAt)=MONTH(GETUTCDATE()) AND YEAR(IssuedAt)=YEAR(GETUTCDATE())")
        };

        return Ok(stats);
    }

    /// <summary>Appuntamenti per mese (ultimi 6 mesi)</summary>
    [HttpGet("appointments-by-month")]
    public async Task<IActionResult> AppointmentsByMonth()
    {
        using var conn = _db.CreateConnection();
        var data = await conn.QueryAsync("""
            SELECT
                FORMAT(ScheduledAt,'yyyy-MM') AS Month,
                COUNT(*) AS Total,
                SUM(CASE WHEN Status='Completato' THEN 1 ELSE 0 END) AS Completed
            FROM Appointments
            WHERE ScheduledAt >= DATEADD(MONTH,-6,GETUTCDATE())
            GROUP BY FORMAT(ScheduledAt,'yyyy-MM')
            ORDER BY Month
            """);
        return Ok(data);
    }

    /// <summary>Distribuzione pneumatici per stagione</summary>
    [HttpGet("tires-by-season")]
    public async Task<IActionResult> TiresBySeason()
    {
        using var conn = _db.CreateConnection();
        var data = await conn.QueryAsync("""
            SELECT Season, COUNT(*) AS Count, SUM(StockQuantity) AS TotalStock
            FROM Tires WHERE IsActive=1
            GROUP BY Season
            """);
        return Ok(data);
    }
}
