using CommunityToolkit.Mvvm.ComponentModel;

namespace CentroRecargaWPF.Models
{
    public partial class RecargaItem : ObservableObject
    {
        public string Cliente { get; set; } = "";
        public string Operadora { get; set; } = "";
        public decimal Monto { get; set; }
        public string Mensaje { get; set; } = "";
        public string ResumenHistorial => $"Listo {Operadora} - RD${Monto:N2} — {Mensaje}";
    }
}
