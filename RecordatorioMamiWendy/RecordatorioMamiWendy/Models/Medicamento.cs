using System.ComponentModel.DataAnnotations;

namespace RecordatorioMamiWendy.Models
{
    public class Medicamento
    {
        [Key]
        public int IdMedicamento { get; set; }
        public string NombreMedicamento { get; set; }
        public string UsoMedicamento { get; set; }
        public bool EstadoMedicamento { get; set; }

        public Medicamento(string NombreMedicamento, string UsoMedicamento, bool EstadoMedicamento)
        {
            this.NombreMedicamento = NombreMedicamento;
            this.UsoMedicamento = UsoMedicamento;
            this.EstadoMedicamento = EstadoMedicamento;
        }

        public Medicamento() { }
    }
}
