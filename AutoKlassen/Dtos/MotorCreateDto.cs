using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen.Dtos;

public sealed class MotorCreateDto
{
    public required string Hersteller { get; init; }
    public required string Modell { get; init; }
    public required string Treibstoff { get; init; }
    public required float Hubraum { get; init; }
    public required short Leistung { get; init; }
    public required sbyte Zylinder { get; init; }
}