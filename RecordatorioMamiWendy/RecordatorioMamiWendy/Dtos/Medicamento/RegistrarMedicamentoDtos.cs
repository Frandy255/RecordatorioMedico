using System.ComponentModel.DataAnnotations;

namespace RecordatorioMamiWendy.Dtos.Medicamento
{
    public class RegistrarMedicamentoDtos
    {
        [Required]
        public string NombreMedicamento { get; set; }
        public string UsoMedicamento { get; set; }
        [Required]
        public bool Estado {  get; set; }
    }
}
