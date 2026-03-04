namespace AutoKlassen.Dtos;

public sealed class FahrzeugDetailsDto
{
    public required int Id { get; init; }
    public required string FahrzeugTyp { get; init; }

    public required string Marke { get; init; }
    public required string Modell { get; init; }
    public required short Baujahr { get; init; }
    public required sbyte Sitzbezuege { get; init; }

    public required int MotorId { get; init; }
    public required string MotorLabel { get; init; }

    public required int ReifenId { get; init; }
    public required string ReifenLabel { get; init; }

    public string? Besitzer { get; init; }
}