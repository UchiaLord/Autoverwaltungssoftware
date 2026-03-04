using System;
using System.Collections.Generic;

namespace AutoKlassen;

public class Personen
{
    public int Id { get; private set; }

    public string Vorname { get; private set; } = string.Empty;
    public string Nachname { get; private set; } = string.Empty;
    public DateOnly Geburtsdatum { get; private set; }
    public string Adresse { get; private set; } = string.Empty;

    public List<Fahrzeug> Fahrzeuge { get; private set; } = new();

    protected Personen() { } // EF

    public Personen(string vorname, string nachname, DateOnly geburtsdatum, string adresse)
    {
        SetVorname(vorname);
        SetNachname(nachname);
        SetGeburtsdatum(geburtsdatum);
        SetAdresse(adresse);
    }

    public void SetVorname(string vorname)
    {
        if (string.IsNullOrWhiteSpace(vorname))
            throw new ArgumentException("Vorname darf nicht leer sein.");

        Vorname = vorname.Trim();
    }

    public void SetNachname(string nachname)
    {
        if (string.IsNullOrWhiteSpace(nachname))
            throw new ArgumentException("Nachname darf nicht leer sein.");

        Nachname = nachname.Trim();
    }

    public void SetGeburtsdatum(DateOnly geburtsdatum)
    {
        Geburtsdatum = geburtsdatum;
    }

    public void SetAdresse(string adresse)
    {
        if (string.IsNullOrWhiteSpace(adresse))
            throw new ArgumentException("Adresse darf nicht leer sein.");

        Adresse = adresse.Trim();
    }
}