using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
                EstadoMedicamento = RegMedDtos.EstadoMedicamento
            };

            var resultado = await IMedicamento.RegistrarMedicamento(medicamentoModel);

            if (!resultado)
            {
                return BadRequest("Error, no se ha podido registrar el medicamento");
            }
            return Ok("Se ha registrado correctamente el medicamento");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerMedicamentoUnico(int id)
        {
            var mediUnic = await IMedicamento.ObtenerMedicamentoUnicoServ(id);

            if (mediUnic == null)
            {
                return NotFound("El Id no ha sido encontrado");
            }

            var mediDtos = new ObtenerMedicamentoDtos
            {
                NombreMedicamento = mediUnic.NombreMedicamento,
                EstadoMedicamento = mediUnic.EstadoMedicamento,
                UsoMedicamento = mediUnic.UsoMedicamento
            };


            return Ok(mediDtos);

        }

        [HttpGet]
        public IActionResult Get()
        {
            var medicam = IMedicamento.ObtenerMedicamentoTodos();

            return Ok(medicam);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarMedicamento(int id, [FromBody] ActualizarMedicamentoDtos amd)
        {
            var actMed = await IMedicamento.ActualizarMedicamento(id, amd);

            if (actMed == null)
            {
                return BadRequest("Id no encontrado o incapaz de actualizarse");
            }
            else
            {
                return Ok(actMed);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarMedicamento(int id)
        {
            bool result = await IMedicamento.EliminarMedicamento(id);

            if (result == true)
            {
                return Ok($"El Id {id} ha sido eliminado correctamente");
            }
            else
            {
                return BadRequest($"No se ha eliminado el id {id}");
            }
        }
    }
}
