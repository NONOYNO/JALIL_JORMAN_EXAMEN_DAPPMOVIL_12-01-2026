using practica_examen1.Models;
using practica_examen1.Services;

namespace practica_examen1.ViewModels
{
    public class ProductosListViewModel : BaseViewModel
    {
        private readonly IProductoService _productoService;
        private List<Producto> _productos;
        private string _terminoBusqueda = string.Empty;
        private Producto? _productoSeleccionado;

        public ProductosListViewModel(IProductoService productoService)
        {
            _productoService = productoService;
            _productos = new List<Producto>();
            Title = "Gestión de Productos";
            
            CargarProductosCommand = new Command(async () => await CargarProductos());
            AgregarProductoCommand = new Command(async () => await AgregarProducto());
            EditarProductoCommand = new Command<Producto>(async (p) => await EditarProducto(p));
            EliminarProductoCommand = new Command<Producto>(async (p) => await EliminarProducto(p));
            BuscarCommand = new Command(async () => await BuscarProductos());
        }

        public List<Producto> Productos
        {
            get => _productos;
            set => SetProperty(ref _productos, value);
        }

        public string TerminoBusqueda
        {
            get => _terminoBusqueda;
            set
            {
                SetProperty(ref _terminoBusqueda, value);
                if (string.IsNullOrWhiteSpace(value))
                {
                    Task.Run(async () => await CargarProductos());
                }
            }
        }

        public Producto? ProductoSeleccionado
        {
            get => _productoSeleccionado;
            set => SetProperty(ref _productoSeleccionado, value);
        }

        public Command CargarProductosCommand { get; }
        public Command AgregarProductoCommand { get; }
        public Command<Producto> EditarProductoCommand { get; }
        public Command<Producto> EliminarProductoCommand { get; }
        public Command BuscarCommand { get; }

        public async Task CargarProductos()
        {
            try
            {
                IsBusy = true;
                Productos = await _productoService.ObtenerTodosAsync();
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", $"Error al cargar productos: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task AgregarProducto()
        {
            await Shell.Current.GoToAsync("ProductoDetalle");
        }

        private async Task EditarProducto(Producto producto)
        {
            if (producto == null) return;
            
            var navigationParameter = new Dictionary<string, object>
            {
                { "ProductoId", producto.Id }
            };
            
            await Shell.Current.GoToAsync("ProductoDetalle", navigationParameter);
        }

        private async Task EliminarProducto(Producto producto)
        {
            if (producto == null) return;

            var confirmar = await Application.Current!.MainPage!.DisplayAlert(
                "Confirmar Eliminación",
                $"¿Está seguro de eliminar el producto '{producto.Nombre}'?",
                "Sí",
                "No"
            );

            if (confirmar)
            {
                try
                {
                    IsBusy = true;
                    var resultado = await _productoService.EliminarAsync(producto.Id);
                    
                    if (resultado)
                    {
                        await Application.Current!.MainPage!.DisplayAlert("Éxito", "Producto eliminado correctamente", "OK");
                        await CargarProductos();
                    }
                    else
                    {
                        await Application.Current!.MainPage!.DisplayAlert("Error", "No se pudo eliminar el producto", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await Application.Current!.MainPage!.DisplayAlert("Error", $"Error al eliminar: {ex.Message}", "OK");
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        private async Task BuscarProductos()
        {
            try
            {
                IsBusy = true;
                if (string.IsNullOrWhiteSpace(TerminoBusqueda))
                {
                    Productos = await _productoService.ObtenerTodosAsync();
                }
                else
                {
                    Productos = await _productoService.BuscarAsync(TerminoBusqueda);
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", $"Error al buscar: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void OnAppearing()
        {
            Task.Run(async () => await CargarProductos());
        }
    }
}
