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

        private Timer? _timerShortPress;
        private Timer? _timerLongPress;
        private KeyInfo _info;

        public KeyService(KeyInfo info)
        {
            _info = info;
        }

        public void ShortPressKey()
        {
            if (_timerShortPress == null)
            {
                foreach (var key in _info.Keys)
                    KeySimulator.SimulateKeyPress(key); 

                _timerShortPress = new(s => LongPressKey(), null, LONG_PRESS_DELAY, Timeout.Infinite);
            }
        }

        public void LongPressKey()
        {
            if (_timerLongPress == null)
            {
                _timerLongPress = new Timer(s =>
                {
					foreach (var key in _info.Keys)
						KeySimulator.SimulateKeyPress(key);
                }, null, 0, PRESS_TICK);
            }
        }

        public void ReleaseKey()
        {
            if (_timerShortPress != null || _timerLongPress != null)
            {
                _timerShortPress?.Dispose();
                _timerShortPress = null;
                _timerLongPress?.Dispose();
                _timerLongPress = null;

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
