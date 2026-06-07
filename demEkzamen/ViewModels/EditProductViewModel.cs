using CommunityToolkit.Mvvm.ComponentModel;
using demEkzamen.Models;
using CommunityToolkit.Mvvm.Input;
using demEkzamen.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demEkzamen.ViewModels
{
    public partial class EditProductViewModel : ViewModelBase
    {
        [ObservableProperty]
        Product editProduct;

        [ObservableProperty]
        List<Category> categories;

        [ObservableProperty]
        List<Models.Type> types;

        [ObservableProperty]
        List<Manufacturer> manufacturers;

        [ObservableProperty]
        List<Provider> providers;

        [ObservableProperty]
        string message = " ";

        [ObservableProperty]
        private bool canDelete = true; // Флаг, можно ли удалить товар

        [ObservableProperty]
        bool absolutDelete = false;  // подтверждение удадения товара

        public EditProductViewModel(Product product)
        {
            EditProduct = db.Products.FirstOrDefault(x => x.Id == product.Id);  // НАЙТИ ЗАНОВО ИЗ БАЗЫ !!!! она во ViewModelBase
            Categories = db.Categories.ToList();
            Types = db.Types.ToList();
            Manufacturers = db.Manufacturers.ToList();
            Providers = db.Providers.ToList();

            // проверка на наличие товара в заказе
            bool isInOrders = db.Details.Any(x => x.ProductId == EditProduct.Id);
            CanDelete = !isInOrders;
        }

        [RelayCommand]
        public void GoBack() => MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel();

        [RelayCommand]
        public void Save()
        {
            if (EditProduct.Price >= 0 && EditProduct.Count >= 0 && EditProduct.Sale >= 0)
            {
                db.SaveChanges();
                MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel();
            }
            else if (EditProduct.Price < 0)
            {
                Message = "цена товара не может быть отрицательной";
            }
            else if (EditProduct.Count < 0)
            {
                Message = "количество товара не может быть отрицательным";
            }
            else if (EditProduct.Sale < 0)
            {
                Message = "скидка не может быть отрицательной";
            }
        }

        [RelayCommand]
        public void YesAbsolutDelete()
        {
            AbsolutDelete = true;
            Delete();
        }

        [RelayCommand]
        public void NoAbsolutDelete()
        {
            MainWindowViewModel.Instanse.PageSwitcher = new EditProductViewModel(EditProduct);
        }

        [RelayCommand]
        public void Delete()
        {
            if (!CanDelete)
            {
                Message = "товар находится в заказе!";
                return;
            }
            else if (AbsolutDelete)
            {
                db.Products.Remove(EditProduct);
                db.SaveChanges();
                MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel();
            }
        }
    }
}
