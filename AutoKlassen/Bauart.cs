using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen;

public class Bauart
{
    public int Id { get; private set; }
    public string Bezeichnung { get; private set; } = string.Empty;

    private Bauart() { } // EF

    public Bauart(string bezeichnung) => Bezeichnung = bezeichnung;
}
