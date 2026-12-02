using System.ComponentModel.DataAnnotations;

namespace RecordatorioMamiWendy.Models
{
    public class Toma
    {
        [Key]
        public int IdToma {  get; set; }
        public string Estado {  get; set; }
        public string? Comentario { get; set; }
        public int HorarioId { get; set; }
    }
}
