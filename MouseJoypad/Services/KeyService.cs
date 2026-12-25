using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoypad.Models;

using SharpHook.Data;
using SharpHook.Simulation;

using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoypad.Services
{
    public class KeyService
    {
        private static EventSimulator KeySimulator = EventSimulator.Create("MouseJoyPad");
        private static List<Action> ServiceCache = new();

        private GlobalSettings _settings;
        private Timer? _timerPress;
        private KeyInfo _info;
        private Action _disableThis;

        public KeyService(KeyInfo info)
        {
            _info = info;

            _settings = Ioc.Default.GetRequiredService<GlobalSettings>();
            _settings.PropertyChanged += Settings_PropertyChanged;
            _disableThis = ReleaseKey;
        }

        public void PressKey()
        {
            if (_settings.DisableAllService == false && _timerPress == null)
            {
                ServiceCache.Add(_disableThis);

                var td = new Thread(() =>
                {
                    foreach (var key in _info.Keys)
                    {
                        KeySimulator.SimulateKeyPress(key);
                        Thread.Sleep(_settings.KeyPressTick);
                    }

                });
                td.Start();

                _timerPress = new Timer(s =>
                {
					foreach (var key in _info.Keys)
						KeySimulator.SimulateKeyPress(key);
                }, null, _settings.KeyLongPressDelay, _settings.KeyPressTick);
            }
        }

        public void ReleaseKey()
        {
            if (_timerPress != null)
            {
                ServiceCache.Remove(_disableThis);

                _timerPress?.Dispose();
                _timerPress = null;

				var td = new Thread(() =>
				{
					foreach (var key in _info.Keys.Reverse<KeyCode>())
					{
						KeySimulator.SimulateKeyRelease(key);
						Thread.Sleep(_settings.KeyPressTick);
					}
				});
				td.Start();
            }
        }

        private void Settings_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_settings.DisableAllService))
            {
                while (ServiceCache.Count != 0)
                {
                    ServiceCache[0]();
                }
            }
        }
    }
}
