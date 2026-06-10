using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CentroRecargaWPF.Interfaces;
using CentroRecargaWPF.Models;

namespace CentroRecargaWPF.ViewModels
{
    
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServicioRecarga _servicio;

       
        [ObservableProperty]
        private string _nombreCliente = "";

        [ObservableProperty]
       
        [NotifyCanExecuteChangedFor(nameof(RecargarCommand))]
        private string _matricula = "";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RecargarCommand))]
        private string? _operadoraSeleccionada;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RecargarCommand))]
        private string _montoTexto = "";

        [ObservableProperty]
        private bool _estaProcesando = false;

        [ObservableProperty]
        private string _mensajeEstado = "Ingresa tus datos para realizar una recarga.";

        public List<string> Operadoras { get; } = new()
        {
            "Claro",
            "Altice",
            "Viva"
        };

        public ObservableCollection<RecargaItem> Historial { get; } = new();

        public MainViewModel(IServicioRecarga servicio)
        {
            _servicio = servicio;
        }

        [RelayCommand(CanExecute = nameof(CanRecargar))]
        private async Task Recargar()
        {
            EstaProcesando = true;
            MensajeEstado  = "Conectando con la operadora... espera manito ";

            var resultado = await _servicio.ProcesarRecargaAsync(
                NombreCliente,
                OperadoraSeleccionada!,
                decimal.Parse(MontoTexto)
            );

            Historial.Insert(0, resultado);

            MontoTexto        = "";
            MensajeEstado     = $" Recarga completada — {resultado.Mensaje}";
            EstaProcesando    = false;
        }

        private bool CanRecargar()
        {

            if (Matricula != "2023-4341") return false;

            if (string.IsNullOrWhiteSpace(OperadoraSeleccionada)) return false;

            if (!decimal.TryParse(MontoTexto, out decimal monto) || monto <= 0) return false;

            if (EstaProcesando) return false;

            return true;
        }
    }
}
