
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace CBTPRDM_PROVA2;

public partial class MapaPage : ContentPage
{
    public MapaPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await CarregarLocalizacao();
    }

    private async void AtualizarLocalizacao(object sender, EventArgs e)
    {
        await CarregarLocalizacao();
    }

    private async Task CarregarLocalizacao()
    {
        try
        {
            var permissao = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (permissao != PermissionStatus.Granted)
            {
                CoordenadasLabel.Text = "Permissão de localização negada.";
                return;
            }

            var localizacao = await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10)));

            if (localizacao == null)
            {
                CoordenadasLabel.Text = "Não foi possível obter sua localização.";
                return;
            }

            CoordenadasLabel.Text =
                $"Latitude: {localizacao.Latitude:F6}\n" +
                $"Longitude: {localizacao.Longitude:F6}";

            Mapa.MoveToRegion(
                MapSpan.FromCenterAndRadius(
                    localizacao,
                    Distance.FromKilometers(1)));

            Mapa.Pins.Clear();

            Mapa.Pins.Add(new Pin
            {
                Label = "Você está aqui",
                Location = localizacao,
                Type = PinType.Place
            });

            // Tenta identificar o endereço
            try
            {
                var enderecos = await Geocoding.Default.GetPlacemarksAsync(
                    localizacao.Latitude,
                    localizacao.Longitude);

                var endereco = enderecos?.FirstOrDefault();

                if (endereco != null)
                {
                    EnderecoLabel.Text =
                        $"{endereco.Thoroughfare}, {endereco.SubThoroughfare}\n" +
                        $"{endereco.SubLocality} - {endereco.Locality}\n" +
                        $"{endereco.AdminArea}, {endereco.CountryName}";
                }
                else
                {
                    EnderecoLabel.Text = "Endereço não encontrado.";
                }
            }
            catch
            {
                EnderecoLabel.Text = "Não foi possível identificar o endereço.";
            }
        }
        catch (Exception ex)
        {
            CoordenadasLabel.Text = $"Erro ao obter localização: {ex.Message}";
        }
    }
}
