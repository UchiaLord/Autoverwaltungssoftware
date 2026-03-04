using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AutoKlassen.Repos;

public sealed class FahrzeugRepository : IFahrzeugRepository
{
    private readonly FahrzeugDbContext _db;

    public FahrzeugRepository(FahrzeugDbContext db)
    {
        _db = db;
    }

    public Task<Fahrzeug?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _db.Fahrzeuge
            .Include(f => f.Marke)
            .Include(f => f.Motor)
            .Include(f => f.Reifen).ThenInclude(r => r.Bauart)
            .Include(f => f.Personen) // <- sollte nach DbContext-Fix sauber funktionieren
            .FirstOrDefaultAsync(f => f.Id == id, ct);
    }

    public Task<List<Fahrzeug>> ListAsync(CancellationToken ct = default)
    {
        return _db.Fahrzeuge
            .Include(f => f.Marke)
            .Include(f => f.Motor)
            .Include(f => f.Reifen).ThenInclude(r => r.Bauart)
            .Include(f => f.Personen) // <- sollte nach DbContext-Fix sauber funktionieren
            .ToListAsync(ct);
    }

    public Task AddAsync(Fahrzeug fahrzeug, CancellationToken ct = default)
    {
        _db.Fahrzeuge.Add(fahrzeug);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Fahrzeug fahrzeug, CancellationToken ct = default)
    {
        _db.Fahrzeuge.Remove(fahrzeug);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }
}