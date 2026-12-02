using RecordatorioMamiWendy.Data;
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
    }
}
