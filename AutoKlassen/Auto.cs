using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen;

public class Auto : Fahrzeug
{
    private Auto() { } // EF

    public Auto(int markeId, string modell, short baujahr, int motorId, int reifenId, sbyte sitzbezuege)
        : base(markeId, modell, baujahr, motorId, reifenId, sitzbezuege)
    {
    }
}
