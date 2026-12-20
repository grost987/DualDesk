
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using DualDesk.ViewModels.Shell;

namespace DualDesk
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
            DetectMonitors();
        }

        private void DetectMonitors()
        {
            var monitors = Screen.AllScreens
                .OrderBy(screen => screen.Primary ? 0 : 1)
                .ToArray();

            if (monitors.Length < 2)
            {
                Monitor1Text.Text = monitors.Length > 0
                    ? $"{monitors[0].DeviceName} — {monitors[0].Bounds.Width} x {monitors[0].Bounds.Height}"
                    : "Монитор не обнаружен";

                Monitor2Text.Text = "Монитор не обнаружен";

                System.Windows.MessageBox.Show(
                    "Для работы DualDesk необходимо подключить два монитора.",
                    "DualDesk"
                );

                return;
            }

            Monitor1Text.Text =
                $"{monitors[0].DeviceName} — {monitors[0].Bounds.Width} x {monitors[0].Bounds.Height}";

            Monitor2Text.Text =
                $"{monitors[1].DeviceName} — {monitors[1].Bounds.Width} x {monitors[1].Bounds.Height}";
        }
    }
}
