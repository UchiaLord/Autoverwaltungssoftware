using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen;

public class Marke
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private Marke() { } // EF

    public Marke(string name) => Name = name;
}
