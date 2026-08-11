using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace Clock
{
    internal class AnimationHandler
    {
        private MainWindow _window;
        public AnimationHandler(MainWindow mainWindow) 
        {
            _window = mainWindow;
        }

        public void showAnimation()
        {
            Storyboard sb = (Storyboard)_window.FindResource("showStoryboardAnimation");
            sb.Begin();
        }
        public void hideAnimation()
        {

            Storyboard sb = (Storyboard)_window.FindResource("hideStoryboardAnimation");
            sb.Begin();
        }


    }
}
