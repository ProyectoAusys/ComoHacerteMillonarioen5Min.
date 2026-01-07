using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS.Views
{
    public partial class ResumenMensualPage : ContentPage
    {
        public ResumenMensualPage()
        {
            InitializeComponent();
            BindingContext = new ResumenMensualViewModel();
        }
    }
}
