using FluentValidation;

namespace DGOL.API.DTOs.Appointments;

public record AppointmentResponseDto(
    int Id,
    string CustomerName,
    string CustomerPhone,
    string LicensePlate,
    string VehicleModel,
    DateTime ScheduledAt,
    string ServiceType,
    string Status,
    string? Notes
);

public record CreateAppointmentDto(
    string CustomerName,
    string CustomerPhone,
    string LicensePlate,
    string VehicleModel,
    DateTime ScheduledAt,
    string ServiceType,
    string? Notes
);

public record UpdateAppointmentStatusDto(string Status);

public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
{
    private static readonly string[] ValidServiceTypes = ["CambioGomme", "Deposito", "Ritiro"];

    public CreateAppointmentDtoValidator()
    {
        RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CustomerPhone).NotEmpty().MaximumLength(30);
        RuleFor(x => x.LicensePlate).NotEmpty().MaximumLength(20);
        RuleFor(x => x.VehicleModel).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ScheduledAt).GreaterThan(DateTime.UtcNow)
            .WithMessage("La data dell'appuntamento deve essere futura.");
        RuleFor(x => x.ServiceType).Must(s => ValidServiceTypes.Contains(s))
            .WithMessage("Tipo servizio non valido. Valori: CambioGomme, Deposito, Ritiro.");
    }
}
