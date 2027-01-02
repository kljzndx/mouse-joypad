using CommunityToolkit.Mvvm.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;

using MouseJoypad.Helpers;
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
        private MouseStickWindow? _mouseWd;

        protected override void OnStartup(StartupEventArgs e)
        {
            UwpX.Init();

            var st = GlobalSettings.Load();
            var hook = new SimpleGlobalHook();
			hook.RunAsync();
			
            Ioc.Default.ConfigureServices(new ServiceCollection()
                .AddSingleton(st)
                .AddSingleton(hook)

                .BuildServiceProvider());

            MainWindow = new MainWindow(st);
            MainWindow.Show();
            MainWindow.Closed += (s, e) => { hook.Stop(); this.Shutdown(); };

            if (st.EnableFloatDpad)
                ShowMouseWd();

            st.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(st.EnableFloatDpad))
                {
                    if (st.EnableFloatDpad)
                        ShowMouseWd();
                    else
                        CloseMouseWd();
                }
            };
        }

        private void ShowMouseWd()
        {
            if (_mouseWd != null)
                return;

            _mouseWd = new();
            _mouseWd.Show();
            _mouseWd.Hide();
        }

        private void CloseMouseWd()
        {
            _mouseWd?.Close();
            _mouseWd = null;
        }
    }

}
