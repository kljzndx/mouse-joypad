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
        public const int PRESS_TICK = 30;
        public const int LONG_PRESS_DELAY = 500;

        private static EventSimulator KeySimulator = EventSimulator.Create("MouseJoyPad");

        private Timer? _timerPress;
        private KeyInfo _info;

        public KeyService(KeyInfo info)
        {
            _info = info;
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
                        Thread.Sleep(PRESS_TICK);
                    }

                });
                td.Start();

                _timerPress = new Timer(s =>
                {
					foreach (var key in _info.Keys)
						KeySimulator.SimulateKeyPress(key);
                }, null, LONG_PRESS_DELAY, PRESS_TICK);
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
						Thread.Sleep(PRESS_TICK);
					}
				});
				td.Start();
            }
        }

    }
}
