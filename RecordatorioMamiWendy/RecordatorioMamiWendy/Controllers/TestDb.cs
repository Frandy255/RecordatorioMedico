using Microsoft.EntityFrameworkCore;
using RecordatorioMamiWendy.Data;
using RecordatorioMamiWendy.Models;

namespace RecordatorioMamiWendy.Controllers
{

    public class TestDb
    {
        public void ejecutar()
        {
            //var options = new DbContextOptionsBuilder<RecordatorioDbContext>()
            //    .UseSqlite("Data Source=recordatorio.db")
            //    .Options;

            //using var context = new RecordatorioDbContext(options);

            ////var medicamento = new Medicamento
            ////    (
            ////        IdMedicamento: 2,
            ////        NombreMedicamento: "Medicamento-Test",
            ////        UsoMedicamento: "Prueba",
            ////        Estado: true        
            ////    );

            ////context.Medicamentos.Add(medicamento);

            ////context.SaveChanges();

            //var medicamentos = context.Medicamentos.ToList();

            //foreach (var item in medicamentos)
            //{
            //    Console.WriteLine($"{item.IdMedicamento} - {item.NombreMedicamento}");
            //}
             
        }

    }
}
