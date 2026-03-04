using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AutoKlassen;

public class FahrzeugDbContext : DbContext
{
    public DbSet<Personen> Personen => Set<Personen>();
    public DbSet<Fahrzeug> Fahrzeuge => Set<Fahrzeug>();
    public DbSet<Auto> Autos => Set<Auto>();
    public DbSet<Motorrad> Motorraeder => Set<Motorrad>();

    public DbSet<Motor> Motoren => Set<Motor>();
    public DbSet<Reifen> Reifen => Set<Reifen>();
    public DbSet<Marke> Marken => Set<Marke>();
    public DbSet<Bauart> Bauarten => Set<Bauart>();

    public FahrzeugDbContext() { }
    public FahrzeugDbContext(DbContextOptions<FahrzeugDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\mssqllocaldb;Database=Fahrzeugverwaltung;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
            d => d.ToDateTime(TimeOnly.MinValue),
            d => DateOnly.FromDateTime(d));

        modelBuilder.Entity<Personen>(e =>
        {
            e.ToTable("Personen");
            e.HasKey(x => x.Id);

            e.Property(x => x.Vorname).HasMaxLength(100).IsRequired();
            e.Property(x => x.Nachname).HasMaxLength(100).IsRequired();
            e.Property(x => x.Adresse).HasMaxLength(250).IsRequired();

            e.Property(x => x.Geburtsdatum)
                .HasConversion(dateOnlyConverter)
                .HasColumnType("date")
                .IsRequired();

            e.HasMany(x => x.Fahrzeuge)
                .WithOne(x => x.Personen)
                .HasForeignKey(x => x.PersonenId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Marke>(e =>
        {
            e.ToTable("Marken");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<Bauart>(e =>
        {
            e.ToTable("Bauarten");
            e.HasKey(x => x.Id);
            e.Property(x => x.Bezeichnung).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<Motor>(e =>
        {
            e.ToTable("Motoren");
            e.HasKey(x => x.Id);
            e.Property(x => x.Hersteller).HasMaxLength(80).IsRequired();
            e.Property(x => x.Modell).HasMaxLength(80).IsRequired();
            e.Property(x => x.Treibstoff).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<Reifen>(e =>
        {
            e.ToTable("Reifen");
            e.HasKey(x => x.Id);

            e.Property(x => x.Marke).HasMaxLength(80).IsRequired();
            e.Property(x => x.Modell).HasMaxLength(80).IsRequired();

            e.HasOne(x => x.Bauart)
                .WithMany()
                .HasForeignKey(x => x.BauartId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Fahrzeug>(e =>
        {
            e.ToTable("Fahrzeuge");
            e.HasKey(x => x.Id);

            e.Property(x => x.Modell).HasMaxLength(120).IsRequired();

            e.HasOne(x => x.Marke)
                .WithMany()
                .HasForeignKey(x => x.MarkeId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Motor)
                .WithMany()
                .HasForeignKey(x => x.MotorId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Reifen)
                .WithMany()
                .HasForeignKey(x => x.ReifenId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Personen)
                .WithMany(p => p.Fahrzeuge)
                .HasForeignKey(x => x.PersonenId)
                .OnDelete(DeleteBehavior.SetNull);

            e.HasDiscriminator<string>("FahrzeugTyp")
                .HasValue<Auto>("Auto")
                .HasValue<Motorrad>("Motorrad");
        });
    }
}