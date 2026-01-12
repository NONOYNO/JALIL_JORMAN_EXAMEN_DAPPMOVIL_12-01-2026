using practica_examen1.ViewModels;

namespace practica_examen1.Views
{
    [QueryProperty(nameof(ProductoId), "ProductoId")]
    public partial class ProductoDetallePage : ContentPage
    {
        public ProductoDetallePage(ProductoDetalleViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        public string ProductoId { get; set; } = string.Empty;

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
            if (BindingContext is ProductoDetalleViewModel viewModel)
            {
                if (!string.IsNullOrEmpty(ProductoId) && int.TryParse(ProductoId, out int id))
                {
                    await viewModel.CargarProducto(id);
                }
            }
        }
    }
}
