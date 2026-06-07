using CommunityToolkit.Mvvm.ComponentModel;
using demEkzamen.Models;

namespace demEkzamen.ViewModels
{
    public class ViewModelBase : ObservableObject
    {
        protected PostgresContext db = new PostgresContext();
    }
}
