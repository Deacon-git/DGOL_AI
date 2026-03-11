using Dapper;
using DGOL.API.DTOs.Common;
using DGOL.API.Infrastructure;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;

namespace DGOL.API.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly IDbConnectionFactory _db;

    public InvoiceRepository(IDbConnectionFactory db) => _db = db;

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        using var conn = _db.CreateConnection();
        var invoice = await conn.QueryFirstOrDefaultAsync<Invoice>(
            "SELECT * FROM Invoices WHERE Id = @Id", new { Id = id });
        if (invoice is null) return null;
        invoice.Lines = (await conn.QueryAsync<InvoiceLine>(
            "SELECT * FROM InvoiceLines WHERE InvoiceId = @InvoiceId", new { InvoiceId = id })).ToList();
        return invoice;
    }

    public async Task<PagedResult<Invoice>> GetAllAsync(int page, int pageSize, string? status = null)
    {
        using var conn = _db.CreateConnection();
        var where = "WHERE 1=1";
        var p = new DynamicParameters();
        if (!string.IsNullOrEmpty(status)) { where += " AND Status = @Status"; p.Add("Status", status); }

        p.Add("Offset", (page - 1) * pageSize);
        p.Add("PageSize", pageSize);

        var total = await conn.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM Invoices {where}", p);
        var items = await conn.QueryAsync<Invoice>($"""
            SELECT * FROM Invoices {where}
            ORDER BY IssuedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
            """, p);

        return new PagedResult<Invoice> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<int> CreateAsync(Invoice invoice)
    {
        using var conn = _db.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            const string invSql = """
                INSERT INTO Invoices (UserId, InvoiceNumber, CustomerName, CustomerVatNumber, CustomerFiscalCode,
                    CustomerAddress, SubTotal, VatRate, VatAmount, Total, Status, IssuedAt, CreatedAt)
                OUTPUT INSERTED.Id
                VALUES (@UserId, @InvoiceNumber, @CustomerName, @CustomerVatNumber, @CustomerFiscalCode,
                    @CustomerAddress, @SubTotal, @VatRate, @VatAmount, @Total, @Status, @IssuedAt, @CreatedAt)
                """;
            invoice.CreatedAt = DateTime.UtcNow;
            var id = await conn.ExecuteScalarAsync<int>(invSql, invoice, tx);

            foreach (var line in invoice.Lines)
            {
                line.InvoiceId = id;
                await conn.ExecuteAsync("""
                    INSERT INTO InvoiceLines (InvoiceId, Description, Quantity, UnitPrice, LineTotal)
                    VALUES (@InvoiceId, @Description, @Quantity, @UnitPrice, @LineTotal)
                    """, line, tx);
            }

            tx.Commit();
            return id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task UpdateStatusAsync(int id, string status, DateTime? paidAt = null)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            "UPDATE Invoices SET Status=@Status, PaidAt=@PaidAt WHERE Id=@Id",
            new { Id = id, Status = status, PaidAt = paidAt });
    }

    public async Task<string> GenerateInvoiceNumberAsync(int year)
    {
        using var conn = _db.CreateConnection();
        var count = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Invoices WHERE YEAR(IssuedAt) = @Year", new { Year = year });
        return $"DGOL-{year}-{(count + 1):D4}";
    }
}
