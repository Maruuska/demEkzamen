using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demEkzamen.ViewModels
{
    public partial class OrdersViewModel:ViewModelBase
    {
        [RelayCommand]
        public void Exit()
        {
            MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel();
        }
    }
}
