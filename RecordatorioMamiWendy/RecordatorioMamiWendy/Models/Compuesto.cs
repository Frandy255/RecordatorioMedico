using System.ComponentModel.DataAnnotations;

namespace RecordatorioMamiWendy.Models
{
    public class Compuesto
    {
        [Key]
        public int IdCompuesto { get; set; }
        public string NombreCompuesto { get; set; }

    }
}
