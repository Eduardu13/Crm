using Crm.Maui.Views;

namespace Crm.Maui
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Registrar las rutas que estan en la jerarquia visual del Shell

            Routing.RegisterRoute(nameof(CustomerEditPage), typeof(CustomerEditPage)); //Paso importante

            Routing.RegisterRoute(nameof(CustomerDatePage), typeof(CustomerDatePage)); //Paso importante

        }
    }
}
