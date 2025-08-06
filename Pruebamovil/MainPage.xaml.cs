using System;
using Microsoft.Maui.Controls;

namespace Pruebamovil
{
    public partial class MainPage : ContentPage
    {
        private double numero1;
        private double numero2;
        private string operador;
        private bool operacionPendiente = false;

        public MainPage()
        {
            InitializeComponent();
        }

        // Evento para seleccionar un operador
        private void OnOperadorSeleccionado(object sender, EventArgs e)
        {
            if (double.TryParse(NumeroEntrada.Text, out numero1))
            {
                operador = ((Button)sender).Text;
                NumeroEntrada.Text = "";
                operacionPendiente = true;
            }
        }

        private async void OnBackToMainPageClicked(object sender, EventArgs e)
        {
            //await Navigation.PopToRootAsync(); // Regresa directamente a NewPage1

            await Navigation.PushModalAsync(new NewPage1());
        }



        // Evento para calcular el resultado
        private void OnIgualClicked(object sender, EventArgs e)
        {
            if (operacionPendiente && double.TryParse(NumeroEntrada.Text, out numero2))
            {
                double resultado = 0;

                switch (operador)
                {
                    case "+":
                        resultado = numero1 + numero2;
                        break;
                    case "-":
                        resultado = numero1 - numero2;
                        break;
                    case "X":
                        resultado = numero1 * numero2;
                        break;
                    case "/":
                        if (numero2 != 0)
                            resultado = numero1 / numero2;
                        else
                        {
                            ResultadoLabel.Text = "Error: División por 0";
                            return;
                        }
                        break;
                }

                // Mostrar el resultado al lado del campo de entrada
                ResultadoLabel.Text = $"= {resultado}";
                NumeroEntrada.Text = "";
                operacionPendiente = false;
            }


        }
    }
}
