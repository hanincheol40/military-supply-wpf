using System.IO;
using System.Windows;
using MilitarySupply.Services;
using MilitarySupply.ViewModels;
using MilitarySupply.Views;

namespace MilitarySupply
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var path = App.DataPath;
            var service = new SupplyService(path);
            if (!File.Exists(path))
                service.Save();

            DataContext = new MainViewModel(service, new WindowDialogs(this));
        }
    }
}
