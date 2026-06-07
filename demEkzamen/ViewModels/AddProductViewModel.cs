using CommunityToolkit.Mvvm.ComponentModel;
using demEkzamen.Models;
using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.Input;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demEkzamen.ViewModels
{
    public partial class AddProductViewModel : ViewModelBase
    {
        [ObservableProperty]
        Product newProduct = new Product();

        [ObservableProperty]
        Category selectedCategory;

        [ObservableProperty]
        Manufacturer selectedManufacturer;

        [ObservableProperty]
        Provider selectedProvider;

        [ObservableProperty]
        Models.Type selectedType;

        [ObservableProperty]
        List<Category> categories;

        [ObservableProperty]
        List<Models.Type> types;

        [ObservableProperty]
        List<Manufacturer> manufacturers;

        [ObservableProperty]
        List<Provider> providers;

        [ObservableProperty]
        bool absolutBack = false;  // подтверждение выхода

        [ObservableProperty]
        string message;

        public AddProductViewModel()
        {
            Categories = db.Categories.ToList();
            Types = db.Types.ToList();
            Manufacturers = db.Manufacturers.ToList();
            Providers = db.Providers.ToList();
        }

        [RelayCommand]
        public void Save()
        {
            if (SelectedCategory != null && SelectedManufacturer != null && SelectedProvider != null && SelectedType != null)
            {
                NewProduct.CategoryId = SelectedCategory.Id;
                NewProduct.ManufacturerId = SelectedManufacturer.Id;
                NewProduct.ProviderId = SelectedProvider.Id;
                NewProduct.TypeId = SelectedType.Id;
            }

            if (string.IsNullOrWhiteSpace(NewProduct.Articul) ||
                string.IsNullOrWhiteSpace(NewProduct.Unit) ||
                NewProduct.Price < 0 ||
                NewProduct.Sale < 0 ||
                NewProduct.Count < 0 ||
                NewProduct.CategoryId == 0 ||
                NewProduct.ManufacturerId == 0 ||
                NewProduct.ProviderId == 0 ||
                NewProduct.TypeId == 0)
            {
                Message = "заполните все поля";
                return;
            }

            NewProduct.Id = db.Products.Max(x => x.Id) + 1;
            db.Products.Add(NewProduct);
            db.SaveChanges();
            MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel();
        }

        [RelayCommand]
        public void YesAbsolutBack() => MainWindowViewModel.Instanse.PageSwitcher = new UserViewModel();

        [RelayCommand]
        public void NoAbsolutBack() => MainWindowViewModel.Instanse.PageSwitcher = new AddProductViewModel();

        [RelayCommand]
        public void GoBack()
        {

        }
    }
}
