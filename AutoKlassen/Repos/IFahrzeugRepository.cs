using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AutoKlassen.Repos;

public interface IFahrzeugRepository
{
    Task<Fahrzeug?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Fahrzeug>> ListAsync(CancellationToken ct = default);

    Task AddAsync(Fahrzeug fahrzeug, CancellationToken ct = default);
    Task DeleteAsync(Fahrzeug fahrzeug, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}