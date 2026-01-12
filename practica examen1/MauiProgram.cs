using Microsoft.Extensions.Logging;
using practica_examen1.Services;
using practica_examen1.ViewModels;
using practica_examen1.Views;

using Microsoft.Extensions.DependencyInjection;

namespace practica_examen1
{
    public static class MauiProgram
    {
        public static IServiceProvider? Services { get; private set; }

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // Registrar servicios
            builder.Services.AddSingleton<IProductoService, ProductoService>();

            // Registrar ViewModels
            builder.Services.AddTransient<ProductosListViewModel>();
            builder.Services.AddTransient<ProductoDetalleViewModel>();

            // Registrar Views
            builder.Services.AddTransient<ProductosListPage>();
            builder.Services.AddTransient<ProductoDetallePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            Services = app.Services;
            return app;
        }
    }
}
