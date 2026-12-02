using System.ComponentModel.DataAnnotations;

namespace RecordatorioMamiWendy.Models
{
    public class Medicamento
    {
        [Key]
        public int IdMedicamento { get; set; }
        public string NombreMedicamento { get; set; }
        public string UsoMedicamento { get; set; }
        public bool Estado { get; set; }

        public Medicamento(string NombreMedicamento, string UsoMedicamento, bool Estado)
        {
            this.NombreMedicamento = NombreMedicamento;
            this.UsoMedicamento = UsoMedicamento;
            this.Estado = Estado;
        }

        public Medicamento() { }
    }
}
