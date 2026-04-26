using System.Net.Http.Json;

namespace TSI.Practico.MauiApp1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnSearchClicked(object sender, EventArgs e)
        {
            string busqueda = searchBar.Text;

            // 1. Configuración de la URL según la plataforma
            // Si es Android, usamos la IP 10.0.2.2 y tu puerto HTTP 5023
            // Si es Windows, usamos localhost y tu puerto HTTPS 7210
            string url = DeviceInfo.Platform == DevicePlatform.Android
                    ? "http://10.0.2.2:5023/api/PaisesApi/buscar?nombre=" + busqueda
                    : "https://localhost:7210/api/PaisesApi/buscar?nombre=" + busqueda;

            try
            {
                // 2. Creamos el cliente (en Windows ignoramos errores de SSL para desarrollo)
                HttpClient client;
                if (DeviceInfo.Platform == DevicePlatform.WinUI)
                {
                    var handler = new HttpClientHandler();
                    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
                    client = new HttpClient(handler);
                }
                else
                {
                    client = new HttpClient();
                }

                using (client)
                {
                    // 3. Consumimos la API
                    var resultados = await client.GetFromJsonAsync<List<Pais>>(url);

                    paisesCollection.ItemsSource = resultados;

                    if (resultados == null || resultados.Count == 0)
                    {
                        await DisplayAlert("Información", "No se encontraron resultados.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error de Conexión",
                    $"No se pudo conectar a la API.\n\nURL: {url}\n\nDetalle: {ex.Message}",
                    "OK");
            }
        }
    }
}