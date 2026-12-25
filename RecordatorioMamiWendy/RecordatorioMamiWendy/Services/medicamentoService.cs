using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecordatorioMamiWendy.Data;
using RecordatorioMamiWendy.Dtos.Medicamento;
using RecordatorioMamiWendy.Interface;
using RecordatorioMamiWendy.Models;

namespace RecordatorioMamiWendy.Services
{
    public class medicamentoService : IMedicamentoService
    {
        private readonly RecordatorioDbContext dbContext;
        public medicamentoService(RecordatorioDbContext _dbContext)
        {
            this.dbContext = _dbContext;
        }


        public async Task<bool> RegistrarMedicamento(Medicamento medi)
        {
            bool resultado;
            try
            {
                dbContext.Add(medi);
                await dbContext.SaveChangesAsync();
                resultado = true;
            }
            catch (Exception ex)
            {
                resultado = false;
                throw new Exception(ex.ToString());
            }

            return resultado;
        }

        public async Task<List<Medicamento>> ObtenerMedicamentoTodos()
        {
            try
            {
                var medicamento = await dbContext.Medicamentos.ToListAsync();

                return medicamento;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }

        public async Task<Medicamento?> ObtenerMedicamentoUnicoServ(int id)
        {
            try
            {
                var mediUnico = await dbContext.Medicamentos.FindAsync(id);

                return mediUnico;
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<Medicamento> ActualizarMedicamento(int id, ActualizarMedicamentoDtos amd)
        {
            try
            {
                var mediAct = await dbContext.Medicamentos.FindAsync(id);

                if (mediAct != null)
                {
                    mediAct.NombreMedicamento = amd.NombreMedicamento.ToString();
                    mediAct.EstadoMedicamento = amd.EstadoMedicamento;
                    mediAct.UsoMedicamento = amd.UsoMedicamento.ToString();
                         return mediAct;

                }
                else
                {
                         return mediAct;
                    //return NotFoundResult("No se ha encontrado el id");
                }


            }
            catch (Exception ex)
            {
                        throw;
            }
        }

    }
}
