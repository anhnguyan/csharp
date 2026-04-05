using FoodApp.Services;
using FoodApp.Models;

namespace FoodApp;

public partial class MainPage : ContentPage
{
    private readonly LocationService _locationService = new();
    private readonly DataService _dataService = new();
    private readonly GeofenceService _geofence = new();
    private readonly AudioService _audio = new();

    private List<Poi> _pois;

    public MainPage()
    {
        InitializeComponent();
        _pois = _dataService.GetPois();
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        while (true)
        {
            var location = await _locationService.GetLocationAsync();

            if (location == null)
            {
                lblLocation.Text = "Không lấy được GPS...";
                await Task.Delay(3000);
                continue;
            }

            lblLocation.Text = $"Lat: {location.Latitude}, Lng: {location.Longitude}";

            await _geofence.Check(
                location.Latitude,
                location.Longitude,
                _pois,
                _audio
            );

            await Task.Delay(5000);
        }
    }
}