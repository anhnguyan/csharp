using FoodApp.Services;
using FoodApp.Models;
using Microsoft.Maui.ApplicationModel;

namespace FoodApp.Views;

public partial class ScanPage : ContentPage
{
    private readonly DataService _data = new DataService();

    public ScanPage()
    {
        InitializeComponent();
    }

    private async void OnScan(object sender, EventArgs e)
    {
        var selectedId = PoiPicker.SelectedItem?.ToString() ?? "1";
        var poi = _data.GetById(selectedId);
        if (poi != null)
        {
            await ShowPoi(poi);
        }
    }

    private async Task ShowPoi(Poi poi)
    {
        await DisplayAlert(poi.Name, poi.Description, "OK");
        await TextToSpeech.Default.SpeakAsync($"{poi.Name}, {poi.Description}");
        var options = new MapLaunchOptions { NavigationMode = NavigationMode.Driving };
        await Map.Default.OpenAsync(poi.Lat, poi.Lng, options);
    }
}