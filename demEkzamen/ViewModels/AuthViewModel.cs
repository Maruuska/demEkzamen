

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using demEkzamen.Models;
using System.Linq;

namespace demEkzamen.ViewModels
{
    public partial class AuthViewModel: ViewModelBase
    {
        //DunaevaContext db = new DunaevaContext();

        [ObservableProperty]
        string password = "uzWC67";

        [ObservableProperty]
        string login = "94d5ous@gmail.com";

        [ObservableProperty]
        string message;

        [ObservableProperty]
        User currentUser;

        [RelayCommand]
        public void Enter()
        {
            CurrentUser = db.Users.FirstOrDefault(x => x.Login == Login);
            if (CurrentUser == null)
            {
                Message = "неверные данные, пользователь не существует";
            }
            else
            {
                MainWindowViewModel.Instanse.CurrUser = CurrentUser;
                MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel();
            }
        }

        [RelayCommand]
        public void EnterGuest()=> MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel(); // гость
    }
}
