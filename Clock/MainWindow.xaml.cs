using System.Reflection.Metadata.Ecma335;
using System.Security.AccessControl;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using NHotkey;
using NHotkey.Wpf;

namespace Clock
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        private ClockManager clockManager;
        private HotkeyHandler hotkeyHandler;
        private AnimationHandler animationHandler;
        public MainWindow()
        {
            InitializeComponent();
            clockManager = new ClockManager();
            hotkeyHandler = new HotkeyHandler(clockManager);
            animationHandler = new AnimationHandler(this);
            clockManager.timeChanger += clockManager_timeChanged;

            clockManager.showClock += animationHandler.showAnimation;
            clockManager.hideClock += animationHandler.hideAnimation;

            
            
            
        }

        private void clockManager_timeChanged(string time)
        {
            TextBox.Text = time;
        }

    }
}