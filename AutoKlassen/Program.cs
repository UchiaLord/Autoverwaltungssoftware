using System;
using System.Globalization;
using AutoKlassen.Dtos;
using AutoKlassen.Repos;
using AutoKlassen.Services;

namespace AutoKlassen;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        using var db = new FahrzeugDbContext();
        var fahrzeugRepo = new FahrzeugRepository(db);
        var lookupRepo = new LookupRepository(db);
        IFahrzeugService service = new FahrzeugService(fahrzeugRepo, lookupRepo);

        while (true)
        {
            DrawHeader("Fahrzeugverwaltung");

            Console.WriteLine("  1) Fahrzeuge listen");
            Console.WriteLine("  2) Fahrzeug Details (ID)");
            Console.WriteLine("  3) Fahrzeug erstellen (Auto/Motorrad) [GetOrCreate]");
            Console.WriteLine("  4) Fahrzeug updaten [GetOrCreate]");
            Console.WriteLine("  5) Fahrzeug löschen");
            Console.WriteLine("  0) Exit");
            Console.WriteLine();

            var choice = ReadRequired("Auswahl");

            try
            {
                switch (choice)
                {
                    case "1":
                        ListVehicles(service);
                        Pause();
                        break;

                    case "2":
                        ShowVehicleDetails(service);
                        Pause();
                        break;

                    case "3":
                        CreateVehicle(service);
                        Pause();
                        break;

                    case "4":
                        UpdateVehicle(service);
                        Pause();
                        break;

                    case "5":
                        DeleteVehicle(service);
                        Pause();
                        break;

                    case "0":
                        return;

                    default:
                        Warn("Ungültige Auswahl.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                Error(ex.Message);
                Pause();
            }
        }
    }

    private static void ListVehicles(IFahrzeugService service)
    {
        DrawHeader("Fahrzeuge – Liste");
        var list = service.ListAsync().GetAwaiter().GetResult();

        if (list.Count == 0)
        {
            Warn("Keine Fahrzeuge vorhanden.");
            return;
        }

        Console.WriteLine(" ID | Typ      | Marke        | Modell              | BJ   | Besitzer");
        Console.WriteLine("----+----------+--------------+---------------------+------+----------------");

        foreach (var f in list)
        {
            Console.WriteLine(
                $"{f.Id,3} | {Pad(f.FahrzeugTyp, 8)} | {Pad(f.Marke, 12)} | {Pad(f.Modell, 19)} | {f.Baujahr,4} | {f.Besitzer ?? "-"}");
        }
    }

    private static void ShowVehicleDetails(IFahrzeugService service)
    {
        DrawHeader("Fahrzeug – Details");
        var id = ReadInt("ID");

        var f = service.GetAsync(id).GetAwaiter().GetResult();

        Console.WriteLine();
        InfoLine("ID", f.Id.ToString());
        InfoLine("Typ", f.FahrzeugTyp);
        InfoLine("Marke", f.Marke);
        InfoLine("Modell", f.Modell);
        InfoLine("Baujahr", f.Baujahr.ToString());
        InfoLine("Sitzbezüge", f.Sitzbezuege.ToString());
        InfoLine("Motor", $"[{f.MotorId}] {f.MotorLabel}");
        InfoLine("Reifen", $"[{f.ReifenId}] {f.ReifenLabel}");
        InfoLine("Besitzer", f.Besitzer ?? "-");
        Console.WriteLine();
        Success("OK.");
    }

    private static void CreateVehicle(IFahrzeugService service)
    {
        DrawHeader("Fahrzeug – Erstellen (GetOrCreate)");

        var typ = ReadRequired("Typ (Auto/Motorrad)");
        var markeName = ReadRequired("Marke (Name)");
        var modell = ReadRequired("Fahrzeug-Modell");
        var baujahr = ReadShort("Baujahr");
        var sitze = ReadSByte("Sitzbezüge (Zahl)");

        Console.WriteLine();
        Info("Motor-Daten (falls vorhanden -> reuse, sonst create):");
        var motor = ReadMotorCreateDto();

        Console.WriteLine();
        Info("Reifen-Daten (falls vorhanden -> reuse, sonst create):");
        var reifen = ReadReifenCreateDto();

        Console.WriteLine();
        string? vor = null, nach = null, adr = null;
        DateOnly? geb = null;

        var ownerYes = ReadOptional("Besitzer angeben? (j/n)")?.Trim().ToLowerInvariant();
        if (ownerYes is "j" or "ja" or "y" or "yes")
        {
            vor = ReadRequired("Besitzer Vorname");
            nach = ReadRequired("Besitzer Nachname");
            geb = ReadDateOnly("Besitzer Geburtsdatum (YYYY-MM-DD)");
            adr = ReadRequired("Besitzer Adresse");
        }

        var newId = service.CreateAsync(new FahrzeugCreateDto
        {
            FahrzeugTyp = typ,
            MarkeName = markeName,
            Modell = modell,
            Baujahr = baujahr,
            Sitzbezuege = sitze,
            Motor = motor,
            Reifen = reifen,
            BesitzerVorname = vor,
            BesitzerNachname = nach,
            BesitzerGeburtsdatum = geb,
            BesitzerAdresse = adr
        }).GetAwaiter().GetResult();

        Success($"Fahrzeug erstellt: Id={newId}");
    }

    private static void UpdateVehicle(IFahrzeugService service)
    {
        DrawHeader("Fahrzeug – Update (GetOrCreate)");
        var id = ReadInt("Fahrzeug-ID");

        var modell = ReadOptional("Modell (leer = skip)");
        var bj = ReadOptional("Baujahr (leer = skip)");
        var sitze = ReadOptional("Sitze (leer = skip)");
        var markeName = ReadOptional("Marke (Name, leer = skip)");

        MotorCreateDto? newMotor = null;
        var motorChange = ReadOptional("Motor ändern? (j/n)")?.Trim().ToLowerInvariant();
        if (motorChange is "j" or "ja" or "y" or "yes")
            newMotor = ReadMotorCreateDto();

        ReifenCreateDto? newReifen = null;
        var reifenChange = ReadOptional("Reifen ändern? (j/n)")?.Trim().ToLowerInvariant();
        if (reifenChange is "j" or "ja" or "y" or "yes")
            newReifen = ReadReifenCreateDto();

        var removeOwner = ReadOptional("Besitzer entfernen? (j/n)")?.Trim().ToLowerInvariant();
        var setOwner = ReadOptional("Besitzer setzen/ändern? (j/n)")?.Trim().ToLowerInvariant();

        string? vor = null, nach = null, adr = null;
        DateOnly? geb = null;

        if (setOwner is "j" or "ja" or "y" or "yes")
        {
            vor = ReadRequired("Besitzer Vorname");
            nach = ReadRequired("Besitzer Nachname");
            geb = ReadDateOnly("Besitzer Geburtsdatum (YYYY-MM-DD)");
            adr = ReadRequired("Besitzer Adresse");
        }

        var dto = new FahrzeugUpdateDto
        {
            Modell = string.IsNullOrWhiteSpace(modell) ? null : modell,
            Baujahr = string.IsNullOrWhiteSpace(bj) ? null : short.Parse(bj),
            Sitzbezuege = string.IsNullOrWhiteSpace(sitze) ? null : sbyte.Parse(sitze),
            MarkeName = string.IsNullOrWhiteSpace(markeName) ? null : markeName,
            NewMotor = newMotor,
            NewReifen = newReifen,
            RemoveBesitzer = (removeOwner is "j" or "ja" or "y" or "yes") ? true : null,
            BesitzerVorname = vor,
            BesitzerNachname = nach,
            BesitzerGeburtsdatum = geb,
            BesitzerAdresse = adr
        };

        service.UpdateAsync(id, dto).GetAwaiter().GetResult();
        Success("Update OK.");
    }

    private static void DeleteVehicle(IFahrzeugService service)
    {
        DrawHeader("Fahrzeug – Delete");
        var id = ReadInt("Fahrzeug-ID");

        var f = service.GetAsync(id).GetAwaiter().GetResult();

        Console.WriteLine();
        Warn("Du bist dabei, dieses Fahrzeug zu löschen:");
        Console.WriteLine($"  [{f.Id}] {f.FahrzeugTyp} | {f.Marke} {f.Modell} ({f.Baujahr})");
        Console.WriteLine($"  MotorId={f.MotorId} | ReifenId={f.ReifenId} | Besitzer={f.Besitzer ?? "-"}");
        Console.WriteLine();

        var confirm = ReadRequired("Wirklich löschen? (j/n)").Trim().ToLowerInvariant();
        if (confirm is not ("j" or "ja" or "y" or "yes"))
        {
            Warn("Abgebrochen.");
            return;
        }

        service.DeleteAsync(id).GetAwaiter().GetResult();
        Success("Gelöscht.");
    }

    // ---------- DTO Readers ----------

    private static MotorCreateDto ReadMotorCreateDto()
    {
        return new MotorCreateDto
        {
            Hersteller = ReadRequired("Hersteller"),
            Modell = ReadRequired("Motor-Modell"),
            Treibstoff = ReadRequired("Treibstoff"),
            Hubraum = ReadFloat("Hubraum (z.B. 2.0)"),
            Leistung = ReadShort("Leistung (PS)"),
            Zylinder = ReadSByte("Zylinder")
        };
    }

    // WICHTIG: Diese Property-Namen müssen zu deiner echten ReifenCreateDto passen.
    // Wenn build danach meckert: poste "type .\Dtos\ReifenCreateDto.cs"
    private static ReifenCreateDto ReadReifenCreateDto()
    {
        return new ReifenCreateDto
        {
            Marke = ReadRequired("Reifen-Marke"),
            Modell = ReadRequired("Reifen-Modell"),
            BauartBezeichnung = ReadRequired("Bauart (Sommer/Winter/Allwetter)"),
            Geschwindigkeit = ReadShort("Geschwindigkeit"),
            Spikes = ReadBool("Spikes (true/false)"),
            Dimension = ReadShort("Dimension (z.B. 18)")
        };
    }

    // ---------- Console Helpers ----------

    private static void DrawHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("========================================");
        Console.WriteLine($"  {title}");
        Console.WriteLine("========================================");
        Console.WriteLine();
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.Write("Enter zum Fortsetzen...");
        Console.ReadLine();
    }

    private static void InfoLine(string label, string value)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"{label,-12}: ");
        Console.ResetColor();
        Console.WriteLine(value);
    }

    private static void Success(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✓ {msg}");
        Console.ResetColor();
    }

    private static void Warn(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"! {msg}");
        Console.ResetColor();
    }

    private static void Error(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"✗ {msg}");
        Console.ResetColor();
    }

    private static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Warn("Eingabe erforderlich.");
        }
    }

    private static string? ReadOptional(string label)
    {
        Console.Write($"{label}: ");
        var s = Console.ReadLine();
        return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }

    private static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (int.TryParse(s, out var v)) return v;
            Warn("Bitte eine gültige ganze Zahl eingeben.");
        }
    }

    private static short ReadShort(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (short.TryParse(s, out var v)) return v;
            Warn("Bitte eine gültige short Zahl eingeben.");
        }
    }

    private static sbyte ReadSByte(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (sbyte.TryParse(s, out var v)) return v;
            Warn("Bitte eine gültige sbyte Zahl eingeben.");
        }
    }

    private static float ReadFloat(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) return v;
            Warn("Bitte eine gültige float Zahl eingeben (z.B. 2.0).");
        }
    }

    private static bool ReadBool(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (s is "true" or "t" or "1" or "ja" or "j" or "y" or "yes") return true;
            if (s is "false" or "f" or "0" or "nein" or "n" or "no") return false;
            Warn("Bitte true/false eingeben.");
        }
    }

    private static DateOnly ReadDateOnly(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine()?.Trim();
            if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;

            Warn("Format muss YYYY-MM-DD sein (z.B. 1999-05-10).");
        }
    }

    private static string Pad(string s, int len)
    {
        s ??= "";
        if (s.Length >= len) return s[..len];
        return s.PadRight(len);
    }

    private static void Info(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(msg);
        Console.ResetColor();
    }
}