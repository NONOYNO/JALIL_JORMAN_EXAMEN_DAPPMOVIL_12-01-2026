using practica_examen1.Models;
using practica_examen1.Services;

namespace practica_examen1.ViewModels
{
    public class ProductoDetalleViewModel : BaseViewModel
    {
        private readonly IProductoService _productoService;
        private Producto _producto;
        private bool _esNuevo;

        public ProductoDetalleViewModel(IProductoService productoService)
        {
            _productoService = productoService;
            _producto = new Producto();
            _esNuevo = true;
            Title = "Nuevo Producto";

            GuardarCommand = new Command(async () => await GuardarProducto(), () => !IsBusy);
            CancelarCommand = new Command(async () => await Cancelar());
        }

        public Producto Producto
        {
            get => _producto;
            set => SetProperty(ref _producto, value);
        }

        public bool EsNuevo
        {
            get => _esNuevo;
            set
            {
                SetProperty(ref _esNuevo, value);
                Title = value ? "Nuevo Producto" : "Editar Producto";
            }
        }

        public Command GuardarCommand { get; }
        public Command CancelarCommand { get; }

        public async Task CargarProducto(int id)
        {
            try
            {
                IsBusy = true;
                var producto = await _productoService.ObtenerPorIdAsync(id);
                
                if (producto != null)
                {
                    Producto = new Producto
                    {
                        Id = producto.Id,
                        Nombre = producto.Nombre,
                        Descripcion = producto.Descripcion,
                        Precio = producto.Precio,
                        Stock = producto.Stock,
                        Categoria = producto.Categoria,
                        FechaCreacion = producto.FechaCreacion
                    };
                    EsNuevo = false;
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", $"Error al cargar producto: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task GuardarProducto()
        {
            if (!ValidarProducto())
                return;

            try
            {
                IsBusy = true;
                GuardarCommand.ChangeCanExecute();

                bool resultado;
                if (EsNuevo)
                {
                    resultado = await _productoService.CrearAsync(Producto);
                }
                else
                {
                    resultado = await _productoService.ActualizarAsync(Producto);
                }

                if (resultado)
                {
                    await Application.Current!.MainPage!.DisplayAlert(
                        "Éxito",
                        EsNuevo ? "Producto creado correctamente" : "Producto actualizado correctamente",
                        "OK"
                    );
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Application.Current!.MainPage!.DisplayAlert("Error", "No se pudo guardar el producto", "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlert("Error", $"Error al guardar: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
                GuardarCommand.ChangeCanExecute();
            }
        }

        private bool ValidarProducto()
        {
            if (string.IsNullOrWhiteSpace(Producto.Nombre))
            {
                Application.Current!.MainPage!.DisplayAlert("Validación", "El nombre es requerido", "OK");
                return false;
            }

            if (Producto.Precio < 0)
            {
                Application.Current!.MainPage!.DisplayAlert("Validación", "El precio no puede ser negativo", "OK");
                return false;
            }

            if (Producto.Stock < 0)
            {
                Application.Current!.MainPage!.DisplayAlert("Validación", "El stock no puede ser negativo", "OK");
                return false;
            }

            return true;
        }

        private async Task Cancelar()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
