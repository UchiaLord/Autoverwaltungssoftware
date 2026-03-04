using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen.Dtos;

public sealed class ReifenCreateDto
{
    public required string Marke { get; init; }
    public required string Modell { get; init; }

    // statt BauartId: Bezeichnung (GetOrCreate)
    public required string BauartBezeichnung { get; init; }

    public required short Geschwindigkeit { get; init; }
    public required bool Spikes { get; init; }
    public required short Dimension { get; init; }
}