using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecordatorioMamiWendy.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Compuestos",
                columns: table => new
                {
                    IdCompuesto = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NombreCompuesto = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Compuestos", x => x.IdCompuesto);
                });

            migrationBuilder.CreateTable(
                name: "Medicamentos",
                columns: table => new
                {
                    IdMedicamento = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NombreMedicamento = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    UsoMedicamento = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Estado = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicamentos", x => x.IdMedicamento);
                });

            migrationBuilder.CreateTable(
                name: "Horarios",
                columns: table => new
                {
                    IdHorario = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HorarioPrincipal = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MedicamentoId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horarios", x => x.IdHorario);
                    table.ForeignKey(
                        name: "FK_Horarios_Medicamentos_MedicamentoId",
                        column: x => x.MedicamentoId,
                        principalTable: "Medicamentos",
                        principalColumn: "IdMedicamento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "mediComps",
                columns: table => new
                {
                    idMediComp = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MedicamentoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CompuestoId = table.Column<int>(type: "INTEGER", nullable: false),
                    dosis = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mediComps", x => x.idMediComp);
                    table.ForeignKey(
                        name: "FK_mediComps_Compuestos_CompuestoId",
                        column: x => x.CompuestoId,
                        principalTable: "Compuestos",
                        principalColumn: "IdCompuesto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_mediComps_Medicamentos_MedicamentoId",
                        column: x => x.MedicamentoId,
                        principalTable: "Medicamentos",
                        principalColumn: "IdMedicamento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tomas",
                columns: table => new
                {
                    IdToma = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Estado = table.Column<string>(type: "TEXT", maxLength: 25, nullable: false),
                    Comentario = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true, defaultValue: "Comentario omitido"),
                    HorarioId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tomas", x => x.IdToma);
                    table.ForeignKey(
                        name: "FK_tomas_Horarios_HorarioId",
                        column: x => x.HorarioId,
                        principalTable: "Horarios",
                        principalColumn: "IdHorario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_MedicamentoId",
                table: "Horarios",
                column: "MedicamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_mediComps_CompuestoId",
                table: "mediComps",
                column: "CompuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_mediComps_MedicamentoId",
                table: "mediComps",
                column: "MedicamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_tomas_HorarioId",
                table: "tomas",
                column: "HorarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "mediComps");

            migrationBuilder.DropTable(
                name: "tomas");

            migrationBuilder.DropTable(
                name: "Compuestos");

            migrationBuilder.DropTable(
                name: "Horarios");

            migrationBuilder.DropTable(
                name: "Medicamentos");
        }
    }
}
