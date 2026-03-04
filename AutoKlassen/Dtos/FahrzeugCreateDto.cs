namespace AutoKlassen.Dtos;

public sealed class FahrzeugCreateDto
{
    public required string FahrzeugTyp { get; init; } // "Auto" oder "Motorrad"

    public required string MarkeName { get; init; }

    public required string Modell { get; init; }
    public required short Baujahr { get; init; }
    public required sbyte Sitzbezuege { get; init; }

    public required MotorCreateDto Motor { get; init; }
    public required ReifenCreateDto Reifen { get; init; }

    // Besitzer optional (GetOrCreate über Vorname+Nachname+Geburtsdatum)
    public string? BesitzerVorname { get; init; }
    public string? BesitzerNachname { get; init; }
    public DateOnly? BesitzerGeburtsdatum { get; init; }
    public string? BesitzerAdresse { get; init; }
}