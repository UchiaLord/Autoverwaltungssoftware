namespace AutoKlassen.Dtos;

public sealed class FahrzeugUpdateDto
{
    public string? MarkeName { get; init; }
    public string? Modell { get; init; }
    public short? Baujahr { get; init; }
    public sbyte? Sitzbezuege { get; init; }

    // Wenn gesetzt: GetOrCreate -> FK neu setzen
    public MotorCreateDto? NewMotor { get; init; }
    public ReifenCreateDto? NewReifen { get; init; }

    // Besitzer setzen/entfernen
    public bool? RemoveBesitzer { get; init; }
    public string? BesitzerVorname { get; init; }
    public string? BesitzerNachname { get; init; }
    public DateOnly? BesitzerGeburtsdatum { get; init; }
    public string? BesitzerAdresse { get; init; }
}