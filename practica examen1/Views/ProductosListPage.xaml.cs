using practica_examen1.ViewModels;

namespace practica_examen1.Views
{
    public partial class ProductosListPage : ContentPage
    {
        public ProductosListPage(ProductosListViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is ProductosListViewModel viewModel)
            {
                viewModel.OnAppearing();
            }
        }
    }
}
