using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Maui.Models;
using Crm.Maui.Percsistence;

namespace Crm.Maui.ViewModels
{

    //Creamos una viewModel pero para la pagina CustomerEditPage
    public partial class CustomerEditViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]

        private Customer _cust;

        protected Func<Customer, Task> ParentRefreshAction { get; set; }


        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if(query != null)
            {
                if (query.TryGetValue("Item", out var currentCustomer))
                {
                    Cust = (Customer)currentCustomer;
                }
                if (query.TryGetValue("ParameterRefreshAction", out object? parameterRefreshAction))
                {
                    ParentRefreshAction = (Func<Customer, Task>) parameterRefreshAction;
                }
                query.Clear();
            }
        }


        [RelayCommand]

        public async Task SaveAsync() 
        {
            //Guardar el nuevo cliente en la base de datos
            using CrmDbContext dbContext = new CrmDbContext();
            await dbContext.Customers.AddAsync(Cust);
            await dbContext.SaveChangesAsync();

            //Agregar el nuevo cliente a la coleccion del  Customers de la pantalla padre
            // invocando a ParentRefreshAction
            await ParentRefreshAction(Cust);

            await Shell.Current.GoToAsync(".."); /*regresar a la pantalla anterior*/

        }

        
    }
}
