using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoKlassen.Dtos;
using AutoKlassen.Repos;

namespace AutoKlassen.Services;

public sealed class FahrzeugService : IFahrzeugService
{
    private readonly IFahrzeugRepository _fahrzeuge;
    private readonly ILookupRepository _lookup;

    public FahrzeugService(IFahrzeugRepository fahrzeuge, ILookupRepository lookup)
    {
        _fahrzeuge = fahrzeuge;
        _lookup = lookup;
    }

    public async Task<int> CreateAsync(FahrzeugCreateDto dto, CancellationToken ct = default)
    {
        var markeId = await _lookup.GetOrCreateMarkeIdAsync(dto.MarkeName, ct);
        var motorId = await _lookup.GetOrCreateMotorIdAsync(dto.Motor, ct);
        var reifenId = await _lookup.GetOrCreateReifenIdAsync(dto.Reifen, ct);

        var personenId = await _lookup.TryGetOrCreatePersonenIdAsync(
            dto.BesitzerVorname,
            dto.BesitzerNachname,
            dto.BesitzerGeburtsdatum,
            dto.BesitzerAdresse,
            ct);

        Fahrzeug fahrzeug = dto.FahrzeugTyp.Trim().ToLowerInvariant() switch
        {
            "auto" => new Auto(markeId, dto.Modell, dto.Baujahr, motorId, reifenId, dto.Sitzbezuege),
            "motorrad" => new Motorrad(markeId, dto.Modell, dto.Baujahr, motorId, reifenId, dto.Sitzbezuege),
            _ => throw new InvalidOperationException("FahrzeugTyp muss 'Auto' oder 'Motorrad' sein."),
        };

        if (personenId is not null)
            fahrzeug.AssignToPerson(personenId.Value);

        await _fahrzeuge.AddAsync(fahrzeug, ct);
        await _fahrzeuge.SaveChangesAsync(ct);

        return fahrzeug.Id;
    }

    public async Task<FahrzeugDetailsDto> GetAsync(int id, CancellationToken ct = default)
    {
        var f = await _fahrzeuge.GetByIdAsync(id, ct);
        if (f is null) throw new InvalidOperationException("Fahrzeug nicht gefunden.");
        return MapDetails(f);
    }

    public async Task<List<FahrzeugDetailsDto>> ListAsync(CancellationToken ct = default)
    {
        var list = await _fahrzeuge.ListAsync(ct);
        return list.Select(MapDetails).ToList();
    }

    public async Task UpdateAsync(int id, FahrzeugUpdateDto dto, CancellationToken ct = default)
    {
        var f = await _fahrzeuge.GetByIdAsync(id, ct);
        if (f is null) throw new InvalidOperationException("Fahrzeug nicht gefunden.");

        if (dto.Modell is not null) f.SetModell(dto.Modell);
        if (dto.Baujahr is not null) f.SetBaujahr(dto.Baujahr.Value);
        if (dto.Sitzbezuege is not null) f.SetSitzbezuege(dto.Sitzbezuege.Value);

        if (dto.MarkeName is not null)
        {
            var markeId = await _lookup.GetOrCreateMarkeIdAsync(dto.MarkeName, ct);
            f.ChangeMarke(markeId);
        }

        if (dto.RemoveBesitzer == true)
        {
            f.RemovePerson();
        }
        else if (dto.BesitzerVorname is not null || dto.BesitzerNachname is not null || dto.BesitzerGeburtsdatum is not null)
        {
            var pid = await _lookup.TryGetOrCreatePersonenIdAsync(
                dto.BesitzerVorname,
                dto.BesitzerNachname,
                dto.BesitzerGeburtsdatum,
                dto.BesitzerAdresse,
                ct);

            if (pid is not null)
                f.AssignToPerson(pid.Value);
        }

        if (dto.NewMotor is not null)
        {
            var motorId = await _lookup.GetOrCreateMotorIdAsync(dto.NewMotor, ct);
            f.ChangeMotor(motorId);
        }

        if (dto.NewReifen is not null)
        {
            var reifenId = await _lookup.GetOrCreateReifenIdAsync(dto.NewReifen, ct);
            f.ChangeReifen(reifenId);
        }

        await _fahrzeuge.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var f = await _fahrzeuge.GetByIdAsync(id, ct);
        if (f is null) throw new InvalidOperationException("Fahrzeug nicht gefunden.");

        await _fahrzeuge.DeleteAsync(f, ct);
        await _fahrzeuge.SaveChangesAsync(ct);
    }

    private static FahrzeugDetailsDto MapDetails(Fahrzeug f)
    {
        var typ = f is Auto ? "Auto" : f is Motorrad ? "Motorrad" : "Fahrzeug";

        return new FahrzeugDetailsDto
        {
            Id = f.Id,
            FahrzeugTyp = typ,
            Marke = f.Marke.Name,
            Modell = f.Modell,
            Baujahr = f.Baujahr,
            Sitzbezuege = f.Sitzbezuege,
            MotorId = f.MotorId,
            MotorLabel = $"{f.Motor.Hersteller} {f.Motor.Modell} ({f.Motor.Treibstoff}, {f.Motor.Leistung}PS)",
            ReifenId = f.ReifenId,
            ReifenLabel = $"{f.Reifen.Marke} {f.Reifen.Modell} / {f.Reifen.Bauart.Bezeichnung} / {f.Reifen.Dimension}",
            Besitzer = f.Personen is null ? null : $"{f.Personen.Vorname} {f.Personen.Nachname}"
        };
    }
}