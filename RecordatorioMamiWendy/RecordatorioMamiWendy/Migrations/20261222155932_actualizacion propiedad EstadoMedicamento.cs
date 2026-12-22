using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecordatorioMamiWendy.Migrations
{
    /// <inheritdoc />
    public partial class actualizacionpropiedadEstadoMedicamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Estado",
                table: "Medicamentos",
                newName: "EstadoMedicamento");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EstadoMedicamento",
                table: "Medicamentos",
                newName: "Estado");
        }
    }
}
