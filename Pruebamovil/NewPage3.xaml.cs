namespace Pruebamovil;

public partial class NewPage3 : ContentPage
{
	public NewPage3()
	{
		InitializeComponent();
	}


    //// Sobrescribir el método OnBackButtonPressed
    //protected override bool OnBackButtonPressed()
    //{
    //    // Redirigir a NewPage1
    //    Navigation.PushAsync(new NewPage3());

    //    // Eliminar NewPage3 de la pila de navegación
    //    Navigation.RemovePage(this);

    //    // Indicar que el evento ha sido manejado (no se ejecutará la navegación hacia atrás por defecto)
    //    return true;
    //}

    // Método para el botón "Ver" (Calculadora)
    private async void OnCalculadoraButtonClicked(object sender, EventArgs e)
    {
        // Navegar a MainPage (Calculadora)
        await Navigation.PushAsync(new MainPage());

        //Application.Current.MainPage = new NavigationPage(new MainPage());
    }

    // Método para el botón "Continuar" (SIGIE)
    private async void OnSigieButtonClicked(object sender, EventArgs e)
    {
        // Navegar a NewPage2 (SIGIE)
        await Navigation.PushAsync(new NewPage2());

        //Application.Current.MainPage = new NavigationPage(new NewPage2());
    }
}


