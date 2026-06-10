using CentroRecargaWPF.Models;

namespace CentroRecargaWPF.Interfaces
{
    public interface IServicioRecarga
    {
        Task<RecargaItem> ProcesarRecargaAsync(string cliente, string operadora, decimal monto);
    }
}
