using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AutoKlassen.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(FahrzeugDbContext db)
    {
        // Schon seeded?
        if (await db.Marken.AnyAsync()) return;

        var vw = new Marke("Volkswagen");
        var bmw = new Marke("BMW");
        db.Marken.AddRange(vw, bmw);

        var sommer = new Bauart("Sommer");
        var winter = new Bauart("Winter");
        db.Bauarten.AddRange(sommer, winter);

        await db.SaveChangesAsync();

        var m1 = new Motor("VW", "2.0 TDI", "Diesel", 2.0f, 150, 4);
        var m2 = new Motor("BMW", "3.0 R6", "Benzin", 3.0f, 340, 6);
        db.Motoren.AddRange(m1, m2);

        var r1 = new Reifen("Continental", "SportContact", sommer.Id, 240, false, 18);
        var r2 = new Reifen("Michelin", "Alpin", winter.Id, 210, true, 17);
        db.Reifen.AddRange(r1, r2);

        var p1 = new Personen("Max", "Mustermann", new DateOnly(1999, 5, 10), "Wien");
        db.Personen.Add(p1);

        await db.SaveChangesAsync();

        var a1 = new Auto(vw.Id, "Golf", 2019, m1.Id, r1.Id, 5);
        a1.AssignToPerson(p1.Id);

        var bike = new Motorrad(bmw.Id, "S1000RR", 2022, m2.Id, r2.Id, 1);

        db.Fahrzeuge.AddRange(a1, bike);
        await db.SaveChangesAsync();
    }
}