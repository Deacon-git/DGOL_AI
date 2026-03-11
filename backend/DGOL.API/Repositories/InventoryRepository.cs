using Dapper;
using DGOL.API.DTOs.Common;
using DGOL.API.Infrastructure;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;

namespace DGOL.API.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly IDbConnectionFactory _db;

    public InventoryRepository(IDbConnectionFactory db) => _db = db;

    public async Task<InventoryItem?> GetByIdAsync(int id)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<InventoryItem>(
            "SELECT i.*, t.Brand, t.Model, t.Width, t.AspectRatio, t.RimDiameter FROM InventoryItems i LEFT JOIN Tires t ON i.TireId = t.Id WHERE i.Id = @Id",
            new { Id = id });
    }

    public async Task<PagedResult<InventoryItem>> GetAllAsync(int page, int pageSize, string? status = null)
    {
        using var conn = _db.CreateConnection();
        var where = "WHERE 1=1";
        var p = new DynamicParameters();

        if (!string.IsNullOrEmpty(status)) { where += " AND i.Status = @Status"; p.Add("Status", status); }

        p.Add("Offset", (page - 1) * pageSize);
        p.Add("PageSize", pageSize);

        var total = await conn.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM InventoryItems i {where}", p);
        var items = await conn.QueryAsync<InventoryItem>($"""
            SELECT i.*, t.Brand, t.Model, t.Width, t.AspectRatio, t.RimDiameter
            FROM InventoryItems i
            LEFT JOIN Tires t ON i.TireId = t.Id
            {where}
            ORDER BY i.DepositedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
            """, p);

        return new PagedResult<InventoryItem> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<IEnumerable<InventoryItem>> GetByLicensePlateAsync(string licensePlate)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<InventoryItem>(
            "SELECT * FROM InventoryItems WHERE LicensePlate = @LicensePlate ORDER BY DepositedAt DESC",
            new { LicensePlate = licensePlate });
    }

    public async Task<int> CreateAsync(InventoryItem item)
    {
        using var conn = _db.CreateConnection();
        const string sql = """
            INSERT INTO InventoryItems (TireId, CustomerName, LicensePlate, Quantity, StorageLocation, Season, DepositedAt, Status, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@TireId, @CustomerName, @LicensePlate, @Quantity, @StorageLocation, @Season, @DepositedAt, @Status, @CreatedAt)
            """;
        item.CreatedAt = DateTime.UtcNow;
        item.DepositedAt = DateTime.UtcNow;
        return await conn.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task UpdateAsync(InventoryItem item)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync("""
            UPDATE InventoryItems
            SET Status=@Status, PickedUpAt=@PickedUpAt, StorageLocation=@StorageLocation
            WHERE Id=@Id
            """, item);
    }
}
