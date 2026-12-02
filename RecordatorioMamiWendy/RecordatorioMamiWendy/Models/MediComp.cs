using System.ComponentModel.DataAnnotations;

namespace RecordatorioMamiWendy.Models
{
    public class MediComp
    {
        [Key]
        public int idMediComp { get; set; }
        public int MedicamentoId { get; set; }
        public int CompuestoId { get; set; }
        public string dosis {  get; set; }
    }
}
