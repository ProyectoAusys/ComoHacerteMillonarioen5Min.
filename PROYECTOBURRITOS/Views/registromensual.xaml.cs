namespace PROYECTOBURRITOS
{
    public partial class registromensual : ContentPage
    {
        public registromensual()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("PrincipalPage");
        }
    }
}
