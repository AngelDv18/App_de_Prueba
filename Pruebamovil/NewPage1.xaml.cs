using System;
using System.Threading;
using Microsoft.Maui.Controls;

namespace Pruebamovil;

public partial class NewPage1 : ContentPage
{
    private Timer _navigationTimer;
    private const int TiempoEspera = 3000; // Tiempo en milisegundos (7 segundos)

    public NewPage1()
    {
        InitializeComponent();

        // Inicializa el Timer con el tiempo de espera
        _navigationTimer = new Timer(OnTimerElapsed, null, TiempoEspera, Timeout.Infinite);
    }

    private async void OnTimerElapsed(object state)
    {
        // Detener el timer
        _navigationTimer.Dispose();

        // Cambia de página después del tiempo establecido
        await Dispatcher.DispatchAsync(async () =>
        {
            await Navigation.PushAsync(new NewPage3());

            // Si quieres evitar que el usuario regrese a esta pantalla
            Application.Current.MainPage = new NavigationPage(new NewPage3());
        });
    }
}
