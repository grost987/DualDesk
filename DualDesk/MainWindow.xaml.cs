using System.Windows;
using System.Windows.Forms;

namespace DualDesk
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DetectMonitors();
        }

        private void DetectMonitors()
        {
            var monitors = Screen.AllScreens;

            string message = $"Найдено мониторов: {monitors.Length}\n\n";

            foreach (var monitor in monitors)
            {
                message += $"Монитор: {monitor.DeviceName}\n";
                message += $"Разрешение: {monitor.Bounds.Width} x {monitor.Bounds.Height}\n";
                message += $"Основной: {(monitor.Primary ? "Да" : "Нет")}\n\n";
            }

            System.Windows.MessageBox.Show(message, "DualDesk — обнаружение мониторов");
        }
    }
}