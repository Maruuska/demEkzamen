using Avalonia.Controls.Converters;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using demEkzamen.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace demEkzamen.ViewModels
{
    public partial class UserViewModel : ViewModelBase
    {
        [ObservableProperty]
        User currentUser;

        [ObservableProperty]
        string fio;

        [ObservableProperty]
        List<Product> listProducts;

        public List<Product> copyListProducts;  // копия листа товаров для поиска

        [ObservableProperty]
        bool roleUser;  // возможность поиска, сортировки и фильтрации для админа и менеджера

        [ObservableProperty]
        bool isAdmin;  // возможность добавлять товары для админа

        [ObservableProperty]
        string textFind;

        [ObservableProperty]
        List<Provider> listProviders;  // все поставщики для фильтрации

        [ObservableProperty]
        Provider selectedProvider;  // выбранный поставщик

        public UserViewModel()
        {
            CurrentUser = MainWindowViewModel.Instanse.CurrUser ?? new User { Firstname = "Гость" };
            Fio = CurrentUser.Firstname + " " + CurrentUser.Lastname + " " + CurrentUser.Patronymic;
            ListProducts = db.Products.Include(x => x.Category).Include(x => x.Manufacturer).Include(x => x.Provider).Include(x => x.Type).OrderByDescending(x => x.Count).ToList();
            copyListProducts = db.Products.Include(x => x.Category).Include(x => x.Manufacturer).Include(x => x.Provider).Include(x => x.Type).OrderByDescending(x => x.Count).ToList();
            RoleUser = (CurrentUser.RoleId == 1 || CurrentUser.RoleId == 2) ? true : false;
            IsAdmin = CurrentUser.RoleId == 1;

            ListProviders = db.Providers.ToList();

            //элемент "Все поставщики" в начало списка
            var allProvidersOption = new Provider
            {
                Id = 3,
                Name = "Все поставщики"
            };
            ListProviders.Insert(0, allProvidersOption);

            // по умолчанию "Все поставщики"
            SelectedProvider = allProvidersOption;
        }

        private void AllFilters()
        {
            List<Product> filteredProducts = copyListProducts;

            // Поиск по всем доступным текстовым полям
            if (!string.IsNullOrWhiteSpace(TextFind))
            {
                // Разбиваем строку поиска на части
                var searchTerms = TextFind.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var term in searchTerms)
                {
                    if (!string.IsNullOrWhiteSpace(term))
                    {
                        filteredProducts = filteredProducts.Where(x =>
                            (x.Provider.Name.Contains(term, StringComparison.OrdinalIgnoreCase) == true) ||
                            (x.Manufacturer.Name.Contains(term, StringComparison.OrdinalIgnoreCase) == true) ||
                            (x.Category.Name.Contains(term, StringComparison.OrdinalIgnoreCase) == true) ||
                            (x.Description.Contains(term, StringComparison.OrdinalIgnoreCase) == true))
                            .ToList();
                    }
                }
            }

            // Фильтр по поставщику (3 = все поставщики)
            if (SelectedProvider.Id != 3)
            {
                filteredProducts = filteredProducts.Where(x => x.ProviderId == SelectedProvider.Id).ToList();
            }

            ListProducts = filteredProducts;
        }

        partial void OnTextFindChanged(string value)
        {
            AllFilters();
        }

        partial void OnSelectedProviderChanged(Provider value)
        {
            AllFilters();
        }

        public void QuantitySort(int sortType)
        {
            switch (sortType)
            {
                case 1:
                    {
                        ListProducts = ListProducts.OrderByDescending(x => x.Count).ToList();
                        break;
                    }
                case 2:
                    {
                        ListProducts = ListProducts.OrderBy(x => x.Count).ToList();
                        break;
                    }
            }
        }

        // PUBLIC !!!!!
        public void EditProduct(Product product)
        {
            if (CurrentUser.RoleId != 1)
            {
                return;
            }

            MainWindowViewModel.Instanse.PageSwitcher = new EditProductViewModel(product); // редактирование товара
        }

        [RelayCommand]
        public void Exit()
        {
            MainWindowViewModel.Instanse.CurrUser = null;
            MainWindowViewModel.Instanse.PageSwitcher = new AuthViewModel(); // выход
        }

        [RelayCommand]
        public void AddProduct()
        {
            MainWindowViewModel.Instanse.PageSwitcher = new AddProductViewModel(); // добавление товара
        }

        [RelayCommand]
        public void Orders()
        {
            MainWindowViewModel.Instanse.PageSwitcher = new OrdersViewModel(); // заказы
        }
    }
}
