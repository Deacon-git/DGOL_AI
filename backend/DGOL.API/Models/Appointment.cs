namespace DGOL.API.Models;

public class Appointment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public DateTime ScheduledAt { get; set; }
    public string ServiceType { get; set; } = string.Empty; // CambioGomme | Deposito | Ritiro
    public string Status { get; set; } = "Programmato";     // Programmato | Completato | Annullato
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
