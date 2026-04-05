using Microsoft.Maui.Devices.Sensors;

namespace FoodApp.Services;

public class LocationService
{
    public async Task<Location?> GetLocationAsync()
    {
        try
        {
            var req = new GeolocationRequest(GeolocationAccuracy.High);
            return await Geolocation.Default.GetLocationAsync(req);
        }
        catch
        {
            return null;
        }
    }
}