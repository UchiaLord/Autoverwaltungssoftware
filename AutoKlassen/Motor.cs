using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen;

public class Motor
{
    public int Id { get; private set; }

    public string Hersteller { get; private set; } = string.Empty;
    public string Modell { get; private set; } = string.Empty;
    public string Treibstoff { get; private set; } = string.Empty;

    public float Hubraum { get; private set; }
    public short Leistung { get; private set; }
    public sbyte Zylinder { get; private set; }

    private Motor() { } // EF

    public Motor(string hersteller, string modell, string treibstoff, float hubraum, short leistung, sbyte zylinder)
    {
        Hersteller = hersteller;
        Modell = modell;
        Treibstoff = treibstoff;
        Hubraum = hubraum;
        Leistung = leistung;
        Zylinder = zylinder;
    }
}

