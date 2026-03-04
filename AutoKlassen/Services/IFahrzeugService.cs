using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoKlassen.Dtos;

namespace AutoKlassen.Services;

public interface IFahrzeugService
{
    Task<int> CreateAsync(FahrzeugCreateDto dto, CancellationToken ct = default);
    Task<FahrzeugDetailsDto> GetAsync(int id, CancellationToken ct = default);
    Task<List<FahrzeugDetailsDto>> ListAsync(CancellationToken ct = default);
    Task UpdateAsync(int id, FahrzeugUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}