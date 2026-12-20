using DualDesk.ViewModels.Base;

namespace DualDesk.ViewModels.Shell
{
    public class MainWindowViewModel : ViewModelBase
    {
        private string _title = "DualDesk Multiseat";
        private string _statusText = "●  СИСТЕМА АКТИВНА";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }
    }
}
