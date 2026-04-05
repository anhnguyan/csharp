using FoodApp.Models;

namespace FoodApp.Services;

public class GeofenceService
{
    private readonly GeoService _geo = new();

    public async Task Check(double lat, double lng, List<Poi> pois, AudioService audio)
    {
        foreach (var poi in pois)
        {
            var d = _geo.Distance(lat, lng, poi.Lat, poi.Lng);

            if (d < 50)
            {
                if (!poi.IsTriggered &&
                    DateTime.Now - poi.LastTriggered > TimeSpan.FromMinutes(2))
                {
                    poi.IsTriggered = true;
                    poi.LastTriggered = DateTime.Now;

                    await audio.Speak($"Bạn đang đến gần {poi.Name}");
                }
            }
            else
            {
                poi.IsTriggered = false;
            }
        }
    }
}