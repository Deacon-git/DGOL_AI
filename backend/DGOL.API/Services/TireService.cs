using DGOL.API.DTOs.Common;
using DGOL.API.DTOs.Tires;
using DGOL.API.Models;
using DGOL.API.Repositories.Interfaces;

namespace DGOL.API.Services;

public interface ITireService
{
    Task<PagedResult<TireResponseDto>> GetAllAsync(int page, int pageSize, string? season, string? brand);
    Task<TireResponseDto> GetByIdAsync(int id);
    Task<TireResponseDto> CreateAsync(CreateTireDto dto);
    Task<TireResponseDto> UpdateAsync(int id, UpdateTireDto dto);
    Task DeleteAsync(int id);
    Task<IEnumerable<TireResponseDto>> SearchAsync(string query);
}

public class TireService : ITireService
{
    private readonly ITireRepository _repo;

    public TireService(ITireRepository repo) => _repo = repo;

    public async Task<PagedResult<TireResponseDto>> GetAllAsync(int page, int pageSize, string? season, string? brand)
    {
        var result = await _repo.GetAllAsync(page, pageSize, season, brand);
        return new PagedResult<TireResponseDto>
        {
            Items = result.Items.Select(ToDto),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<TireResponseDto> GetByIdAsync(int id)
    {
        var tire = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Pneumatico con ID {id} non trovato.");
        return ToDto(tire);
    }

    public async Task<TireResponseDto> CreateAsync(CreateTireDto dto)
    {
        var tire = new Tire
        {
            Brand = dto.Brand,
            Model = dto.Model,
            Width = dto.Width,
            AspectRatio = dto.AspectRatio,
            RimDiameter = dto.RimDiameter,
            Season = dto.Season,
            SpeedIndex = dto.SpeedIndex,
            LoadIndex = dto.LoadIndex,
            PurchasePrice = dto.PurchasePrice,
            SalePrice = dto.SalePrice,
            StockQuantity = dto.StockQuantity
        };
        tire.Id = await _repo.CreateAsync(tire);
        return ToDto(tire);
    }

    public async Task<TireResponseDto> UpdateAsync(int id, UpdateTireDto dto)
    {
        var tire = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Pneumatico con ID {id} non trovato.");

        if (dto.Brand is not null) tire.Brand = dto.Brand;
        if (dto.Model is not null) tire.Model = dto.Model;
        if (dto.PurchasePrice.HasValue) tire.PurchasePrice = dto.PurchasePrice.Value;
        if (dto.SalePrice.HasValue) tire.SalePrice = dto.SalePrice.Value;
        if (dto.StockQuantity.HasValue) tire.StockQuantity = dto.StockQuantity.Value;
        if (dto.IsActive.HasValue) tire.IsActive = dto.IsActive.Value;

        await _repo.UpdateAsync(tire);
        return ToDto(tire);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repo.DeleteAsync(id);
        if (!deleted) throw new KeyNotFoundException($"Pneumatico con ID {id} non trovato.");
    }

    public async Task<IEnumerable<TireResponseDto>> SearchAsync(string query)
    {
        var tires = await _repo.SearchAsync(query);
        return tires.Select(ToDto);
    }

    private static TireResponseDto ToDto(Tire t) => new(
        t.Id, t.Brand, t.Model, t.Width, t.AspectRatio, t.RimDiameter,
        t.Season, t.SpeedIndex, t.LoadIndex, t.PurchasePrice, t.SalePrice,
        t.StockQuantity, t.IsActive,
        Size: $"{t.Width}/{t.AspectRatio} R{t.RimDiameter}"
    );
}
