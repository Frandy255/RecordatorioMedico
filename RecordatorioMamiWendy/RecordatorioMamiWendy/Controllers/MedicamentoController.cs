using Microsoft.AspNetCore.Mvc;
using RecordatorioMamiWendy.Dtos.Medicamento;
using RecordatorioMamiWendy.Interface;
using RecordatorioMamiWendy.Models;

namespace RecordatorioMamiWendy.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class MedicamentoController : ControllerBase
    {
        private readonly IMedicamentoService IMedicamento;

        public MedicamentoController(IMedicamentoService _IMedicamento)
        {
            this.IMedicamento = _IMedicamento;
        }


        [HttpPost]
        public async Task<IActionResult> RegistrarMedicamento([FromBody] RegistrarMedicamentoDtos RegMedDtos)
        {
            Medicamento medicamentoModel = new Medicamento
            {
                NombreMedicamento = RegMedDtos.NombreMedicamento,
                UsoMedicamento = RegMedDtos.UsoMedicamento,
                Estado = RegMedDtos.Estado
            };

            var resultado = await IMedicamento.RegistrarMedicamento(medicamentoModel);

            if (!resultado)
            {
               return BadRequest("Error, no se ha podido registrar el medicamento");
            }

            return Ok("Se ha registrado correctamente el medicamento");
        }
    }
}
