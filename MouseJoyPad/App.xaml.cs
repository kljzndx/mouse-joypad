using CommunityToolkit.Mvvm.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;

using MouseJoyPad.Models;

using System.Configuration;
using System.Data;
using System.Windows;

namespace MouseJoyPad
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private MainWindow? _mainWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            Ioc.Default.ConfigureServices(new ServiceCollection()
                .AddSingleton(GlobalSettings.Load())
                .BuildServiceProvider());

            _mainWindow = new();
            _mainWindow.Show();
            _mainWindow.Closed += (s, e) => Shutdown();
            this.MainWindow = _mainWindow;
        }
    }

}
