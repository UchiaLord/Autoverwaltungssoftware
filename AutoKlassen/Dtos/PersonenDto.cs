using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoKlassen.Dtos;

public sealed class PersonenDto
{
    public required string Vorname { get; init; }
    public required string Nachname { get; init; }
    public required DateOnly Geburtsdatum { get; init; }
    public required string Adresse { get; init; }
}
