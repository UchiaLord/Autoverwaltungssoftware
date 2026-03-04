using System;
using System.Threading;
using System.Threading.Tasks;
using AutoKlassen.Dtos;
using Microsoft.EntityFrameworkCore;

namespace AutoKlassen.Repos;

public sealed class LookupRepository : ILookupRepository
{
    private readonly FahrzeugDbContext _db;

    public LookupRepository(FahrzeugDbContext db)
    {
        _db = db;
    }

    public async Task<int> GetOrCreateMarkeIdAsync(string name, CancellationToken ct = default)
    {
        name = (name ?? "").Trim();
        if (name.Length == 0) throw new InvalidOperationException("MarkeName darf nicht leer sein.");

        var existing = await _db.Marken.FirstOrDefaultAsync(x => x.Name == name, ct);
        if (existing is not null) return existing.Id;

        var created = new Marke(name);
        _db.Marken.Add(created);
        await _db.SaveChangesAsync(ct);
        return created.Id;
    }

    public async Task<int> GetOrCreateMotorIdAsync(MotorCreateDto dto, CancellationToken ct = default)
    {
        var hersteller = (dto.Hersteller ?? "").Trim();
        var modell = (dto.Modell ?? "").Trim();
        var treibstoff = (dto.Treibstoff ?? "").Trim();

        if (hersteller.Length == 0 || modell.Length == 0 || treibstoff.Length == 0)
            throw new InvalidOperationException("Motor: Hersteller/Modell/Treibstoff dürfen nicht leer sein.");

        var existing = await _db.Motoren.FirstOrDefaultAsync(x =>
            x.Hersteller == hersteller &&
            x.Modell == modell &&
            x.Treibstoff == treibstoff &&
            x.Hubraum == dto.Hubraum &&
            x.Leistung == dto.Leistung &&
            x.Zylinder == dto.Zylinder, ct);

        if (existing is not null) return existing.Id;

        var created = new Motor(hersteller, modell, treibstoff, dto.Hubraum, dto.Leistung, dto.Zylinder);
        _db.Motoren.Add(created);
        await _db.SaveChangesAsync(ct);
        return created.Id;
    }

    public async Task<int> GetOrCreateReifenIdAsync(ReifenCreateDto dto, CancellationToken ct = default)
    {
        var marke = (dto.Marke ?? "").Trim();
        var modell = (dto.Modell ?? "").Trim();

        if (marke.Length == 0 || modell.Length == 0)
            throw new InvalidOperationException("Reifen: Marke/Modell dürfen nicht leer sein.");

        // >>> HIER ggf. anpassen, falls Property anders heißt <<<
        // Erwartet: dto.BauartBezeichnung (string)
        var bauartBezeichnung = (dto.BauartBezeichnung ?? "").Trim();
        if (bauartBezeichnung.Length == 0)
            throw new InvalidOperationException("Reifen: BauartBezeichnung darf nicht leer sein.");

        var bauart = await _db.Bauarten.FirstOrDefaultAsync(x => x.Bezeichnung == bauartBezeichnung, ct);
        if (bauart is null)
        {
            bauart = new Bauart(bauartBezeichnung);
            _db.Bauarten.Add(bauart);
            await _db.SaveChangesAsync(ct);
        }

        var bauartId = bauart.Id;

        var existing = await _db.Reifen.FirstOrDefaultAsync(x =>
            x.Marke == marke &&
            x.Modell == modell &&
            x.BauartId == bauartId &&
            x.Geschwindigkeit == dto.Geschwindigkeit &&
            x.Spikes == dto.Spikes &&
            x.Dimension == dto.Dimension, ct);

        if (existing is not null) return existing.Id;

        var created = new Reifen(marke, modell, bauartId, dto.Geschwindigkeit, dto.Spikes, dto.Dimension);
        _db.Reifen.Add(created);
        await _db.SaveChangesAsync(ct);
        return created.Id;
    }

    public async Task<int?> TryGetOrCreatePersonenIdAsync(
        string? vorname,
        string? nachname,
        DateOnly? geburtsdatum,
        string? adresse,
        CancellationToken ct = default)
    {
        vorname = (vorname ?? "").Trim();
        nachname = (nachname ?? "").Trim();
        adresse = (adresse ?? "").Trim();

        if (vorname.Length == 0 || nachname.Length == 0 || geburtsdatum is null)
            return null;

        var existing = await _db.Personen.FirstOrDefaultAsync(x =>
            x.Vorname == vorname &&
            x.Nachname == nachname &&
            x.Geburtsdatum == geburtsdatum.Value, ct);

        if (existing is not null)
        {
            // Adresse NICHT überschreiben, weil bei dir kein public setter existiert.
            return existing.Id;
        }

        if (adresse.Length == 0) return null;

        var created = new Personen(vorname, nachname, geburtsdatum.Value, adresse);
        _db.Personen.Add(created);
        await _db.SaveChangesAsync(ct);
        return created.Id;
    }
}