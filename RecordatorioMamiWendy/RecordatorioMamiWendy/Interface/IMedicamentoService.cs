using RecordatorioMamiWendy.Dtos.Medicamento;
using RecordatorioMamiWendy.Models;

namespace RecordatorioMamiWendy.Interface
{
    public interface IMedicamentoService
    {
        Task<bool> RegistrarMedicamento(Medicamento medicamento);
        Task<Medicamento?> ObtenerMedicamentoUnicoServ(int id);
        Task<List<Medicamento>> ObtenerMedicamentoTodos();
        Task<ActualizarMedicamentoDtos> ActualizarMedicamento(int id, ActualizarMedicamentoDtos medicamento);
        //Task<Medicamento?> ObtenerMedicamentoUnico(int id);
        //Task<bool> ActualizarMedicamento(int id, Medicamento medicamento);
        //Task<bool> EliminarMedicamento(int id);
        //Task<Medicamento> ObtenerMedicamentoNombre(string nombre);
        //Task<List<Medicamento>> ObtenerMedicamentoValidos();
        //Task<bool> DesactivarMedicamento(int id);
        //Task<bool> ActivarMedicamento(int id);
    }
}
