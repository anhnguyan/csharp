using FoodApp.Models;

namespace FoodApp.Views;

public partial class DetailPage : ContentPage
{
    public DetailPage(Poi poi)
    {
        InitializeComponent();
        name.Text = poi.Name;
        desc.Text = poi.Description;
        img.Source = poi.Image;
    }
}