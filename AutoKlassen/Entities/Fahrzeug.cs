using AutoKlassen;
using System;

namespace AutoKlassen;

public abstract class Fahrzeug
{
    public int Id { get; private set; }

    public int MarkeId { get; private set; }
    public Marke Marke { get; private set; } = null!;

    public string Modell { get; private set; } = string.Empty;
    public short Baujahr { get; private set; }

    public int MotorId { get; private set; }
    public Motor Motor { get; private set; } = null!;

    public int ReifenId { get; private set; }
    public Reifen Reifen { get; private set; } = null!;

    public sbyte Sitzbezuege { get; private set; }

    public int? PersonenId { get; private set; }
    public Personen? Personen { get; private set; }

    protected Fahrzeug() { } // EF

    protected Fahrzeug(int markeId, string modell, short baujahr, int motorId, int reifenId, sbyte sitzbezuege)
    {
        MarkeId = markeId;
        SetModell(modell);
        SetBaujahr(baujahr);
        MotorId = motorId;
        ReifenId = reifenId;
        SetSitzbezuege(sitzbezuege);
    }

    public void SetModell(string modell)
    {
        if (string.IsNullOrWhiteSpace(modell))
            throw new ArgumentException("Modell darf nicht leer sein.");

        Modell = modell.Trim();
    }

    public void SetBaujahr(short baujahr)
    {
        if (baujahr < 1886)
            throw new ArgumentException("Baujahr ist unrealistisch.");

        Baujahr = baujahr;
    }

    public void SetSitzbezuege(sbyte sitzbezuege)
    {
        if (sitzbezuege < 0)
            throw new ArgumentException("Sitzbezuege muss >= 0 sein.");

        Sitzbezuege = sitzbezuege;
    }

    public void ChangeMarke(int markeId) => MarkeId = markeId;
    public void ChangeMotor(int motorId) => MotorId = motorId;
    public void ChangeReifen(int reifenId) => ReifenId = reifenId;

    public void AssignToPerson(int personenId) => PersonenId = personenId;
    public void RemovePerson() => PersonenId = null;
}