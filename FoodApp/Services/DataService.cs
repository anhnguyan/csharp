using FoodApp.Models;

namespace FoodApp.Services;

public class DataService
{
    public List<Poi> GetPois()
    {
        return new List<Poi>
        {
            new Poi
            {
                Id="1",
                Name="Bún bò Huế",
                Description="Ngon chuẩn vị Huế",
                Image="bunbohue.jpeg",
                Lat=10.7626,
                Lng=106.6601
            },
            new Poi
            {
                Id="2",
                Name="Phở Hà Nội",
                Description="Phở truyền thống",
                Image="phohanoi.jpeg",
                Lat=10.763,
                Lng=106.661
            },
            new Poi
            {
                Id="3",
                Name="Cơm tấm",
                Description="Cơm tấm ngon",
                Image="comtam.jpeg",
                Lat=10.873,
                Lng=106.661
            },
            new Poi
            {
                Id="4",
                Name="Bánh mì",
                Description="Bánh mì ngon, bổ, rẻ",
                Image="banhmi.jpeg",
                Lat=11.002,
                Lng=106.661
            },
            new Poi
            {
                Id="5",
                Name="Bánh xèo Miền Tây",
                Description="Bánh xèo chính gốc Miền Tây, ngon ngon giòn giòn",
                Image="banhxeo.jpeg",
                Lat=11.236,
                Lng=106.661
            },
            new Poi
            {
                Id="6",
                Name="Gỏi cuốn",
                Description="Gói cuốn độc lạ",
                Image="goicuon.jpeg",
                Lat=11.972,
                Lng=106.661
            },
            new Poi
            {
                Id="7",
                Name="Trà sữa",
                Description="Trà sữa hot trend vs topping nhà làm",
                Image="trasua.jpeg",
                Lat=12.100,
                Lng=106.661
            }
        };
    }

    public Poi? GetById(string id)
    {
        return GetPois().FirstOrDefault(x => x.Id == id);
    }
}