using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS
{
    public partial class NuevoIngresoPage : ContentPage
    {
        public NuevoIngresoPage()
        {
            InitializeComponent();
            BindingContext = new NuevoIngresoViewModel();
        }
    }
}
