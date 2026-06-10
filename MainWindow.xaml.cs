using System.Windows;
using CentroRecargaWPF.Services;
using CentroRecargaWPF.ViewModels;

namespace CentroRecargaWPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel(new ServicioRecarga());
        }
    }
}