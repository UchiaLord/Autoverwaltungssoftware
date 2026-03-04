using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen;

public class Reifen
{
    public int Id { get; private set; }

    public string Marke { get; private set; } = string.Empty;
    public string Modell { get; private set; } = string.Empty;

    public int BauartId { get; private set; }
    public Bauart Bauart { get; private set; } = null!;

    public short Geschwindigkeit { get; private set; }
    public bool Spikes { get; private set; }
    public short Dimension { get; private set; }

    private Reifen() { } // EF

    public Reifen(string marke, string modell, int bauartId, short geschwindigkeit, bool spikes, short dimension)
    {
        Marke = marke;
        Modell = modell;
        BauartId = bauartId;
        Geschwindigkeit = geschwindigkeit;
        Spikes = spikes;
        Dimension = dimension;
    }
}
