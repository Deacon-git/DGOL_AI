namespace DGOL.API.Models;

public class InventoryItem
{
    public int Id { get; set; }
    public int TireId { get; set; }
    public string? CustomerName { get; set; }
    public string? LicensePlate { get; set; }
    public int Quantity { get; set; }
    public string StorageLocation { get; set; } = string.Empty;
    public string Season { get; set; } = string.Empty; // indicata quando depositata
    public DateTime DepositedAt { get; set; }
    public DateTime? PickedUpAt { get; set; }
    public string Status { get; set; } = "InDeposito"; // InDeposito | Ritirato
    public DateTime CreatedAt { get; set; }

    // join
    public Tire? Tire { get; set; }
}
