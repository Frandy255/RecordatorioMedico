using System.ComponentModel.DataAnnotations;

namespace RecordatorioMamiWendy.Models
{
    public class Horario
    {
        [Key]
        public int IdHorario { get; set; }
        public DateTime HorarioPrincipal { get; set; }
        public int MedicamentoId { get; set; }
    }
}
