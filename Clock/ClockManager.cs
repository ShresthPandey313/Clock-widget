using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Clock
{
    public class ClockManager
    {
        private DispatcherTimer timer;
        public event Action<string> timeChanger;
        public event Action? showClock;
        public event Action? hideClock;
        public ClockManager()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += tick_timer;
        }

        private void tick_timer(object sender, EventArgs e)
        {
            timeChanger?.Invoke(DateTime.Now.ToString("hh:mm tt").ToLower());
        }

        public void start()
        {

            timer.Start();
            showClock?.Invoke();
        }

        public void stop()
        {
            timer.Stop();
            hideClock?.Invoke();
            Application.Current.Shutdown();
           
        }
    }
}
