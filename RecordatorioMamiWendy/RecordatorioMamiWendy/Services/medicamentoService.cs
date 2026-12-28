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

     

        public async Task<ActualizarMedicamentoDtos> ActualizarMedicamento(int id, ActualizarMedicamentoDtos amd)
        {
            var medicam = await dbContext.Medicamentos.FindAsync(id);

            try
            {
                if (medicam == null)
                {
                    return null;
                }
                else
                {
                    medicam.NombreMedicamento = amd.NombreMedicamento;
                    medicam.UsoMedicamento = amd.UsoMedicamento;
                    medicam.EstadoMedicamento = amd.EstadoMedicamento;

                    await dbContext.SaveChangesAsync();
                }

                return amd;
            }

            catch (Exception ex)
            {
                throw;
            }
            
        } 

        public async Task<bool> EliminarMedicamento(int id)
        {
            var medic = await dbContext.Medicamentos.FindAsync(id);
            dbContext.Medicamentos.Remove(medic);
            dbContext.SaveChanges();
            var med = dbContext.Medicamentos.FindAsync(id);

            if (med != null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

    }
}
