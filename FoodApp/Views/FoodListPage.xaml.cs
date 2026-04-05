using FoodApp.Models;
using FoodApp.Services;
using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel;

namespace FoodApp.Views;

public partial class FoodListPage : ContentPage
{
    private readonly DataService _dataService;

    public ObservableCollection<Poi> FoodList { get; set; } = new ObservableCollection<Poi>();

    public FoodListPage()
    {
        InitializeComponent();
        _dataService = new DataService();

        BindingContext = this;

        LoadData();
    }

    private void LoadData()
    {
        var pois = _dataService.GetPois();
        FoodList.Clear();
        foreach (var poi in pois)
            FoodList.Add(poi);
    }

    private async void OnScanClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ScanPage());
    }

    private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
    {
        var poi = e.CurrentSelection.FirstOrDefault() as Poi;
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