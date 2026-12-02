using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Maui.Models;
using Crm.Maui.Percsistence;
using Crm.Maui.Views;
using Microsoft.EntityFrameworkCore;

namespace Crm.Maui.ViewModels
{
    public partial class CustomerDateVIewModel : ObservableObject, IQueryAttributable
    {

        [ObservableProperty]
        private Customer _customer;

        public Func<Customer, Task> ParentRefreshAction { get; set; }

        public virtual void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if(query.TryGetValue("Item", out object? currentItem))
            {

                Customer = (Customer) currentItem;

            }
            if (query.TryGetValue("ParentRefreshAction", out object? parentRefreshAction))
            {
                ParentRefreshAction = (Func<Customer, Task>) parentRefreshAction;         
            }
            query.Clear();
        }

        [RelayCommand]

        public async Task ShowEditFormAsyn()
        {
            CrmDbContext dbContext = new CrmDbContext();    
            Customer? editeItem = await dbContext.Customers.FirstOrDefaultAsync<Customer>(c => c.Id == Customer.Id);

            await Shell.Current.GoToAsync(nameof(CustomerEditPage), parameters: new Dictionary<string, object>
            {
                {"Item", editeItem },
                {"ParentRefreshAction", (Func<Customer, Task>) ItemEditeAsync },
                {"IsNewItem", false}
            });
        }

        public async Task ItemEditeAsync (Customer customer)
        {
            Customer = customer;
            await ParentRefreshAction(customer);
        }

    }
}
