namespace Pruebamovil;
public partial class NewPage2 : ContentPage
{
    public NewPage2()
    {
        InitializeComponent();
    }

    private async void OnContinueButtonClicked(object sender, EventArgs e)
    {
        // Agregar animación al botón al hacer clic
        var button = sender as Button;
        await button.ScaleTo(0.9, 100);
        await button.ScaleTo(1, 100);

        // Navegar a la siguiente página (NewPage1)
        await Navigation.PushAsync(new NewPage1());
    }



    private async void OnBackToMainPageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NewPage1()); // Regresa directamente a NewPage1
    }


}


