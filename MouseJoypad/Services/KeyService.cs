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
        private class KeyPressState
        {
            public KeyPressState(IList<KeyCode> keys)
            {
                IsRunning = true;
                Keys = keys;

                var settings = Ioc.Default.GetRequiredService<GlobalSettings>();

                TheTimer = new Timer(s =>
                {
                    if (s is not KeyPressState st)
                        return;

                    if (st.IsRunning == false)
                    {
                        st.TheTimer.Dispose();
                        return;
                    }

                    foreach (var key in st.Keys)
                        KeySimulator.SimulateKeyPress(key);
                }, this, settings.KeyLongPressDelay + (settings.KeyPressTick * keys.Count), settings.KeyPressTick);
            }

            public bool IsRunning { get; set; }
            public IList<KeyCode> Keys { get; }
            public Timer TheTimer { get; }
        }

        private static EventSimulator KeySimulator = EventSimulator.Create("MouseJoyPad");
        private static List<Action> ServiceCache = new();

        private GlobalSettings _settings;
        private KeyPressState? _state;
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
            if (_settings.DisableAllService == false && _state == null)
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

                _state = new(_info.Keys);
            }
        }

        public void ReleaseKey()
        {
            if (_state != null)
            {
                ServiceCache.Remove(_disableThis);

                _state.IsRunning = false;
                _state = null;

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
