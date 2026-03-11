namespace DGOL.API.Models;

public class Tire
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Width { get; set; }       // es. 205
    public int AspectRatio { get; set; } // es. 55
    public int RimDiameter { get; set; } // es. 16
    public string Season { get; set; } = string.Empty; // Estate | Inverno | AllSeason
    public string SpeedIndex { get; set; } = string.Empty;
    public string LoadIndex { get; set; } = string.Empty;
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
