using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using NHotkey;
using NHotkey.Wpf;

namespace Clock
{
    internal class HotkeyHandler
    {
        private ClockManager _clockManager;
        public HotkeyHandler(ClockManager clockManager) 
        {
            _clockManager = clockManager;
            HotkeyManager.Current.AddOrReplace("Start key", Key.N, ModifierKeys.Control, startKey );
            HotkeyManager.Current.AddOrReplace("End key", Key.Escape, ModifierKeys.None, endKey );
        }

        public void startKey (object sender,  HotkeyEventArgs e)
        {
            _clockManager.start();

                e.Handled = true;

        }

        public void endKey(object sender, HotkeyEventArgs e)
        {
            
            _clockManager.stop();
            //Application.Current.Shutdown();
            e.Handled = true;
        }
    }
}
