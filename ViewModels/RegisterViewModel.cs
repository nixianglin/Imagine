using System.Windows.Input;

namespace Imagine.ViewModels
{
    public class RegisterViewModel : ViewModelBase
    {
        public ICommand GoToLoginCommand { get; }

        public RegisterViewModel(MainViewModel mainVM)
        {
            GoToLoginCommand = new RelayCommand(o => {
                mainVM.CurrentViewModel = new LoginViewModel(mainVM);
            });
        }
    }
}