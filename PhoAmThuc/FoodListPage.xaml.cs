namespace PhoAmThuc;

public partial class FoodListPage : ContentPage
{
    public FoodListPage()
    {
        InitializeComponent();

        collectionView.ItemsSource = new List<Food>
        {
            new Food { Name="Bún Bò Huế", Distance="200m", Rating="⭐ 4.5", Image="bunbohue.jpeg"},
            new Food { Name="Phở Hà Nội", Distance="100m", Rating="⭐ 4.7", Image="phohanoi.jpeg"},
            new Food { Name="Bánh Mì", Distance="50m", Rating="⭐ 4.3", Image="banhmi.jpeg"},
            new Food { Name="Cơm Tấm", Distance="300m", Rating="⭐ 4.6", Image="comtam.jpeg"},
            new Food { Name="Gỏi Cuốn", Distance="150m", Rating="⭐ 4.4", Image="goicuon.jpeg"},
            new Food { Name="Trà Sữa", Distance="80m", Rating="⭐ 4.8", Image="trasua.jpeg"}
        };
    }
}