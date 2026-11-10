using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Maui.Models;
using Crm.Maui.Percsistence;
using Crm.Maui.Views;
using System.Collections.ObjectModel;

namespace Crm.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Customer> _customers;

        [ObservableProperty]
        private bool _refreshing;

        [RelayCommand]

        
        private async Task LoadCustomersAsync()
        {
            await Task.Run(
                ()=>
                    {
                        
                        using CrmDbContext dbContext = new CrmDbContext();

                        Customers = new ObservableCollection<Customer>(dbContext.Customers);

                        Refreshing = false;

                    }
                );

        }

        [RelayCommand]

        private void Showing()
        {

            Refreshing = true;

        }



        [RelayCommand]

        private async Task ShowNewCustomerFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(CustomerEditPage),
                parameters: new Dictionary<string, object> //Construir un objeto y lo enviara al ViewModel
                {

                    {"ParameterRefreshAction" , (Func<Customer,Task>) RefreshAddedAsync}, //envia una funcion
                    {"Item", new Customer() }

                });
        }


        public Task RefreshAddedAsync(Customer addeCustomer) //El parametro que recibe es le cliente y lo envia a customers
        {
            Customers.Add(addeCustomer);
            return Task.CompletedTask;
        }

    }
}
