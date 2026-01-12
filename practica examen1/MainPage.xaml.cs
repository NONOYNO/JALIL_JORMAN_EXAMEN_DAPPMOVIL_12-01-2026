using Microsoft.Extensions.DependencyInjection;
using practica_examen1.Views;

namespace practica_examen1
{
    public partial class MainPage : Shell
    {
        public MainPage()
        {
            InitializeComponent();
            RegisterRoutes();
            LoadInitialPage();
        }

        private void RegisterRoutes()
        {
            Routing.RegisterRoute(nameof(ProductoDetallePage), typeof(ProductoDetallePage));
        }

        private void LoadInitialPage()
        {
            if (MauiProgram.Services != null)
            {
                var productosListPage = MauiProgram.Services.GetRequiredService<ProductosListPage>();
                var shellContent = new ShellContent
                {
                    Title = "Productos",
                    Route = "ProductosList",
                    Content = productosListPage
                };
                Items.Add(shellContent);
                CurrentItem = shellContent;
            }
        }
    }
}
