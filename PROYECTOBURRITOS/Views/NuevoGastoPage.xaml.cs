using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS
{
    public partial class NuevoGastoPage : ContentPage
    {
        public NuevoGastoPage()
        {
            InitializeComponent();
            BindingContext = new NuevoGastoViewModel();
        }
    }
}
