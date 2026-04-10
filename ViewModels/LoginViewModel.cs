using Imagine.ViewModels;
using System.Windows.Input;
namespace Imagine.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public LoginViewModel(MainViewModel mainVM)
        {
            LoginCommand = new RelayCommand(o => {
                mainVM.CurrentViewModel = new DetectionViewModel(mainVM);
            });

            GoToRegisterCommand = new RelayCommand(o => {
                mainVM.CurrentViewModel = new RegisterViewModel(mainVM);
            });
        }
    }
}