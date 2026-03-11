using Dapper;
using DGOL.API.DTOs.Common;
using DGOL.API.Infrastructure;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;

namespace DGOL.API.Repositories;

public class TireRepository : ITireRepository
{
    private readonly IDbConnectionFactory _db;

    public TireRepository(IDbConnectionFactory db) => _db = db;

    public async Task<Tire?> GetByIdAsync(int id)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Tire>(
            "SELECT * FROM Tires WHERE Id = @Id AND IsActive = 1", new { Id = id });
    }

    public async Task<PagedResult<Tire>> GetAllAsync(int page, int pageSize, string? season = null, string? brand = null)
    {
        using var conn = _db.CreateConnection();

        var where = "WHERE IsActive = 1";
        var parameters = new DynamicParameters();

        if (!string.IsNullOrEmpty(season))
        {
            where += " AND Season = @Season";
            parameters.Add("Season", season);
        }
        if (!string.IsNullOrEmpty(brand))
        {
            where += " AND Brand LIKE @Brand";
            parameters.Add("Brand", $"%{brand}%");
        }

        parameters.Add("Offset", (page - 1) * pageSize);
        parameters.Add("PageSize", pageSize);

        var countSql = $"SELECT COUNT(*) FROM Tires {where}";
        var dataSql = $"""
            SELECT * FROM Tires {where}
            ORDER BY Brand, Model
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
            """;

        var total = await conn.ExecuteScalarAsync<int>(countSql, parameters);
        var items = await conn.QueryAsync<Tire>(dataSql, parameters);

        return new PagedResult<Tire>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<int> CreateAsync(Tire tire)
    {
        using var conn = _db.CreateConnection();
        const string sql = """
            INSERT INTO Tires (Brand, Model, Width, AspectRatio, RimDiameter, Season, SpeedIndex, LoadIndex,
                               PurchasePrice, SalePrice, StockQuantity, IsActive, CreatedAt, UpdatedAt)
            OUTPUT INSERTED.Id
            VALUES (@Brand, @Model, @Width, @AspectRatio, @RimDiameter, @Season, @SpeedIndex, @LoadIndex,
                    @PurchasePrice, @SalePrice, @StockQuantity, @IsActive, @CreatedAt, @UpdatedAt)
            """;
        tire.CreatedAt = DateTime.UtcNow;
        tire.UpdatedAt = DateTime.UtcNow;
        return await conn.ExecuteScalarAsync<int>(sql, tire);
    }

    public async Task UpdateAsync(Tire tire)
    {
        using var conn = _db.CreateConnection();
        tire.UpdatedAt = DateTime.UtcNow;
        await conn.ExecuteAsync("""
            UPDATE Tires
            SET Brand=@Brand, Model=@Model, Width=@Width, AspectRatio=@AspectRatio,
                RimDiameter=@RimDiameter, Season=@Season, SpeedIndex=@SpeedIndex, LoadIndex=@LoadIndex,
                PurchasePrice=@PurchasePrice, SalePrice=@SalePrice, StockQuantity=@StockQuantity,
                IsActive=@IsActive, UpdatedAt=@UpdatedAt
            WHERE Id=@Id
            """, tire);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = _db.CreateConnection();
        // soft delete
        var rows = await conn.ExecuteAsync(
            "UPDATE Tires SET IsActive=0, UpdatedAt=@Now WHERE Id=@Id",
            new { Id = id, Now = DateTime.UtcNow });
        return rows > 0;
    }

    public async Task<IEnumerable<Tire>> SearchAsync(string query)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<Tire>("""
            SELECT * FROM Tires
            WHERE IsActive = 1
              AND (Brand LIKE @Q OR Model LIKE @Q OR CAST(Width AS VARCHAR) LIKE @Q)
            ORDER BY Brand, Model
            """, new { Q = $"%{query}%" });
    }
}
