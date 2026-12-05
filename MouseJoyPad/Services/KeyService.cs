using CommunityToolkit.Mvvm.DependencyInjection;

using MouseJoyPad.Models;

using SharpHook.Data;
using SharpHook.Simulation;

using System;
using System.Collections.Generic;
using System.Text;

namespace MouseJoyPad.Services
{
    public class KeyService
    {
        private static EventSimulator KeySimulator = EventSimulator.Create("MouseJoyPad");

        private GlobalSettings _settings;
        private Timer? _timerPress;
        private KeyInfo _info;

        public KeyService(KeyInfo info)
        {
            _info = info;

            _settings = Ioc.Default.GetRequiredService<GlobalSettings>();
        }

        public void PressKey()
        {
            if (_timerPress == null)
            {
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

    }
}
