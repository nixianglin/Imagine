namespace Imagine.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private object _currentViewModel;
        public object CurrentViewModel
        {
            get => _currentViewModel;
            set { _currentViewModel = value; OnPropertyChanged(); }
        }

        public MainViewModel()
        {
            CurrentViewModel = new LoginViewModel(this);
        }
    }
}