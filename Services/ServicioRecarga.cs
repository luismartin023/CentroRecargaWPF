using CentroRecargaWPF.Interfaces;
using CentroRecargaWPF.Models;

namespace CentroRecargaWPF.Services
{
    public class ServicioRecarga : IServicioRecarga
    {
        public async Task<RecargaItem> ProcesarRecargaAsync(string cliente, string operadora, decimal monto)
        {
            await Task.Delay(1500);

            var resultado = new RecargaItem
            {
                Cliente   = cliente,
                Operadora = operadora,
                Monto     = monto,
                Mensaje   = $"Nitido, tu recarga se completo manito, ahora tienes RD${monto:N2} en {operadora}."
            };

            return resultado;
        }
    }
}
