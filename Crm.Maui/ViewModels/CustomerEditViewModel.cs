using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Crm.Maui.Percsistence;
using Microsoft.EntityFrameworkCore;

namespace Crm.Maui.ViewModels
{

    //Creamos una viewModel pero para la pagina CustomerEditPage
    public partial class CustomerEditViewModel : CustomerDateVIewModel
    {
        [ObservableProperty]

        private bool _isNewItem;

        [ObservableProperty]
        private string _customerEditTitle;

        //[ObservableProperty]

        //private Customer _cust;

        //protected Func<Customer, Task> ParentRefreshAction { get; set; }


        public override void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if(query != null)
            {
                //if (query.TryGetValue("Item", out var currentCustomer))
                //{
                //    Cust = (Customer)currentCustomer;
                //}
                //if (query.TryGetValue("ParameterRefreshAction", out object? parameterRefreshAction))
                //{
                //    ParentRefreshAction = (Func<Customer, Task>) parameterRefreshAction;
                //}

                if (query.TryGetValue("IsNewItem", out object? isNew))
                {

                    IsNewItem = (bool)isNew;
                    CustomerEditTitle = IsNewItem ? "Nuevo contacto " : "Editar Contacto";

                }
                base. ApplyQueryAttributes(query);  

                query.Clear();
            }
        }


        [RelayCommand]

        public async Task SaveAsync() 
        {
            //Guardar el nuevo cliente en la base de datos
            using CrmDbContext dbContext = new CrmDbContext();
            if (IsNewItem)
            {
                await dbContext.Customers.AddAsync(Customer);
            }
            else
            { 
                dbContext.Customers.Attach(Customer);
                dbContext.Entry(Customer).State = EntityState.Modified;
            }
            await dbContext.SaveChangesAsync();

            //Agregar/Actualizamos el nuevo cliente a la coleccion del  Customers de la pantalla padre
            // invocando a ParentRefreshAction
            await ParentRefreshAction(Customer);

            await Shell.Current.GoToAsync(".."); /*regresar a la pantalla anterior*/

        }

        
    }
}
