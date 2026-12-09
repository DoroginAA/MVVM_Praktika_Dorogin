using HomeLibrary.Services;
using HomeLibrary.ViewModels;
using System.Configuration;
using System.Data;
using System.Windows;

namespace HomeLibrary
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IDataService dataService = new DataService();
            var mainViewModel = new MainViewModel(dataService);
            var mainWindow = new MainWindow();
            mainWindow.DataContext = mainViewModel;

            mainWindow.Show();
        }
    }

}
