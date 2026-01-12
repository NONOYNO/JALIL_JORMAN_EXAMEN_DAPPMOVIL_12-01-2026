using practica_examen1.Models;

namespace practica_examen1.Services
{
    public class ProductoService : IProductoService
    {
        private List<Producto> _productos;
        private int _ultimoId;

        public ProductoService()
        {
            _productos = new List<Producto>();
            _ultimoId = 0;
            InicializarDatosEjemplo();
        }

        private void InicializarDatosEjemplo()
        {
            var productosEjemplo = new List<Producto>
            {
                new Producto
                {
                    Id = ++_ultimoId,
                    Nombre = "Laptop HP",
                    Descripcion = "Laptop HP 15.6 pulgadas, Intel Core i5",
                    Precio = 899.99m,
                    Stock = 15,
                    Categoria = "Electrónica",
                    FechaCreacion = DateTime.Now.AddDays(-10)
                },
                new Producto
                {
                    Id = ++_ultimoId,
                    Nombre = "Mouse Inalámbrico",
                    Descripcion = "Mouse inalámbrico ergonómico",
                    Precio = 29.99m,
                    Stock = 50,
                    Categoria = "Accesorios",
                    FechaCreacion = DateTime.Now.AddDays(-5)
                },
                new Producto
                {
                    Id = ++_ultimoId,
                    Nombre = "Teclado Mecánico",
                    Descripcion = "Teclado mecánico RGB",
                    Precio = 79.99m,
                    Stock = 25,
                    Categoria = "Accesorios",
                    FechaCreacion = DateTime.Now.AddDays(-3)
                }
            };

            _productos.AddRange(productosEjemplo);
        }

        public Task<List<Producto>> ObtenerTodosAsync()
        {
            return Task.FromResult(_productos.OrderBy(p => p.Nombre).ToList());
        }

        public Task<Producto?> ObtenerPorIdAsync(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(producto);
        }

        public Task<bool> CrearAsync(Producto producto)
        {
            try
            {
                producto.Id = ++_ultimoId;
                producto.FechaCreacion = DateTime.Now;
                _productos.Add(producto);
                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public Task<bool> ActualizarAsync(Producto producto)
        {
            try
            {
                var productoExistente = _productos.FirstOrDefault(p => p.Id == producto.Id);
                if (productoExistente == null)
                    return Task.FromResult(false);

                productoExistente.Nombre = producto.Nombre;
                productoExistente.Descripcion = producto.Descripcion;
                productoExistente.Precio = producto.Precio;
                productoExistente.Stock = producto.Stock;
                productoExistente.Categoria = producto.Categoria;
                productoExistente.FechaActualizacion = DateTime.Now;

                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public Task<bool> EliminarAsync(int id)
        {
            try
            {
                var producto = _productos.FirstOrDefault(p => p.Id == id);
                if (producto == null)
                    return Task.FromResult(false);

                _productos.Remove(producto);
                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public Task<List<Producto>> BuscarAsync(string termino)
        {
            if (string.IsNullOrWhiteSpace(termino))
                return ObtenerTodosAsync();

            var resultados = _productos.Where(p =>
                p.Nombre.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                p.Descripcion.Contains(termino, StringComparison.OrdinalIgnoreCase) ||
                p.Categoria.Contains(termino, StringComparison.OrdinalIgnoreCase)
            ).OrderBy(p => p.Nombre).ToList();

            return Task.FromResult(resultados);
        }
    }
}
