using AplikasiDokumenPernikahan.Wpf.Presentation;
using System.Windows;

namespace AplikasiDokumenPernikahan.Wpf
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
