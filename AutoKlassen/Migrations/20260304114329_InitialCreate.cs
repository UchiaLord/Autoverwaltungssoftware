using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoKlassen.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bauarten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Bezeichnung = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bauarten", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Marken",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marken", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Motoren",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Hersteller = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Modell = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Treibstoff = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Hubraum = table.Column<float>(type: "real", nullable: false),
                    Leistung = table.Column<short>(type: "smallint", nullable: false),
                    Zylinder = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Motoren", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vorname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Nachname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Geburtsdatum = table.Column<DateTime>(type: "date", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reifen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Marke = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Modell = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    BauartId = table.Column<int>(type: "int", nullable: false),
                    Geschwindigkeit = table.Column<short>(type: "smallint", nullable: false),
                    Spikes = table.Column<bool>(type: "bit", nullable: false),
                    Dimension = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reifen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reifen_Bauarten_BauartId",
                        column: x => x.BauartId,
                        principalTable: "Bauarten",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Fahrzeuge",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarkeId = table.Column<int>(type: "int", nullable: false),
                    Modell = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Baujahr = table.Column<short>(type: "smallint", nullable: false),
                    MotorId = table.Column<int>(type: "int", nullable: false),
                    ReifenId = table.Column<int>(type: "int", nullable: false),
                    Sitzbezuege = table.Column<short>(type: "smallint", nullable: false),
                    PersonenId = table.Column<int>(type: "int", nullable: true),
                    FahrzeugTyp = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fahrzeuge", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fahrzeuge_Marken_MarkeId",
                        column: x => x.MarkeId,
                        principalTable: "Marken",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fahrzeuge_Motoren_MotorId",
                        column: x => x.MotorId,
                        principalTable: "Motoren",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Fahrzeuge_Personen_PersonenId",
                        column: x => x.PersonenId,
                        principalTable: "Personen",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Fahrzeuge_Reifen_ReifenId",
                        column: x => x.ReifenId,
                        principalTable: "Reifen",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Fahrzeuge_MarkeId",
                table: "Fahrzeuge",
                column: "MarkeId");

            migrationBuilder.CreateIndex(
                name: "IX_Fahrzeuge_MotorId",
                table: "Fahrzeuge",
                column: "MotorId");

            migrationBuilder.CreateIndex(
                name: "IX_Fahrzeuge_PersonenId",
                table: "Fahrzeuge",
                column: "PersonenId");

            migrationBuilder.CreateIndex(
                name: "IX_Fahrzeuge_ReifenId",
                table: "Fahrzeuge",
                column: "ReifenId");

            migrationBuilder.CreateIndex(
                name: "IX_Reifen_BauartId",
                table: "Reifen",
                column: "BauartId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Fahrzeuge");

            migrationBuilder.DropTable(
                name: "Marken");

            migrationBuilder.DropTable(
                name: "Motoren");

            migrationBuilder.DropTable(
                name: "Personen");

            migrationBuilder.DropTable(
                name: "Reifen");

            migrationBuilder.DropTable(
                name: "Bauarten");
        }
    }
}
