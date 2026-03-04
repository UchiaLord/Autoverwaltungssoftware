using System.Threading;
using System.Threading.Tasks;
using AutoKlassen.Dtos;

namespace AutoKlassen.Repos;

public interface ILookupRepository
{
    Task<int> GetOrCreateMarkeIdAsync(string name, CancellationToken ct = default);

    Task<int> GetOrCreateMotorIdAsync(MotorCreateDto dto, CancellationToken ct = default);

    // ReifenCreateDto enthält bei dir KEIN BauartId -> wir resolven Bauart intern aus der DTO
    Task<int> GetOrCreateReifenIdAsync(ReifenCreateDto dto, CancellationToken ct = default);

    Task<int?> TryGetOrCreatePersonenIdAsync(
        string? vorname,
        string? nachname,
        DateOnly? geburtsdatum,
        string? adresse,
        CancellationToken ct = default);
}