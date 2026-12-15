using CommunityToolkit.Mvvm.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;

using MouseJoypad.Models;
using MouseJoypad.Views;

using SharpHook;

using System.Configuration;
using System.Data;
using System.Windows;

namespace MouseJoypad
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private MainWindow? _mainWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            var st = GlobalSettings.Load();
			var hook = new SimpleGlobalHook();
			hook.RunAsync();
			
            Ioc.Default.ConfigureServices(new ServiceCollection()
                .AddSingleton(st)
                .AddSingleton(hook)

                .BuildServiceProvider());

            _mainWindow = new(st);
            _mainWindow.Show();
            _mainWindow.Closed += (s, e) => { hook.Stop(); this.Shutdown(); };
            this.MainWindow = _mainWindow;
        }
    }

}
