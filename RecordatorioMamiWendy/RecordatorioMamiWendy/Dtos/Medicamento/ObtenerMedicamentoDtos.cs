using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordatorioMamiWendy.Dtos.Medicamento
{
    public class ObtenerMedicamentoDtos
    {
       [Required]
       public string NombreMedicamento { get; set; }
       public bool EstadoMedicamento { get; set; }
       public string UsoMedicamento { get; set; }
        
    }
}
