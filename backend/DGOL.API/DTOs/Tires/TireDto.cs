using FluentValidation;

namespace DGOL.API.DTOs.Tires;

public record TireResponseDto(
    int Id,
    string Brand,
    string Model,
    int Width,
    int AspectRatio,
    int RimDiameter,
    string Season,
    string SpeedIndex,
    string LoadIndex,
    decimal PurchasePrice,
    decimal SalePrice,
    int StockQuantity,
    bool IsActive,
    string Size  // computed: "205/55 R16"
);

public record CreateTireDto(
    string Brand,
    string Model,
    int Width,
    int AspectRatio,
    int RimDiameter,
    string Season,
    string SpeedIndex,
    string LoadIndex,
    decimal PurchasePrice,
    decimal SalePrice,
    int StockQuantity
);

public record UpdateTireDto(
    string? Brand,
    string? Model,
    decimal? PurchasePrice,
    decimal? SalePrice,
    int? StockQuantity,
    bool? IsActive
);

public class CreateTireDtoValidator : AbstractValidator<CreateTireDto>
{
    private static readonly string[] ValidSeasons = ["Estate", "Inverno", "AllSeason"];

    public CreateTireDtoValidator()
    {
        RuleFor(x => x.Brand).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Width).InclusiveBetween(100, 400);
        RuleFor(x => x.AspectRatio).InclusiveBetween(20, 90);
        RuleFor(x => x.RimDiameter).InclusiveBetween(10, 26);
        RuleFor(x => x.Season).Must(s => ValidSeasons.Contains(s))
            .WithMessage("Stagione non valida. Valori: Estate, Inverno, AllSeason.");
        RuleFor(x => x.PurchasePrice).GreaterThan(0);
        RuleFor(x => x.SalePrice).GreaterThan(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
    }
}
