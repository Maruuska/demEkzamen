using CommunityToolkit.Mvvm.ComponentModel;
using demEkzamen.Models;

namespace demEkzamen.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        ViewModelBase pageSwitcher;

        public static MainWindowViewModel Instanse {  get; set; }

        public User CurrUser;

        public MainWindowViewModel()
        {
            Instanse = this;
            pageSwitcher = new AuthViewModel();
        }
    }
}
