namespace FoodApp.Models;

public class Poi
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";

    public double Lat { get; set; }
    public double Lng { get; set; }

    public bool IsTriggered { get; set; }
    public DateTime LastTriggered { get; set; } = DateTime.MinValue;

    public double DistanceValue { get; set; }
    public string Distance => $"{DistanceValue:0} m";

    public string Rating { get; set; } = "⭐ 4.5";
}