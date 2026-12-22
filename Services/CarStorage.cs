using System.IO;
using System.Text.Json;
using GarageCarManager.Models;

namespace GarageCarManager.Services;

public static class CarStorage
{
    private static readonly string FilePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cars.json");

    public static List<Car> Load()
    {
        if (!File.Exists(FilePath)) return new List<Car>();
        var json = File.ReadAllText(FilePath);
        return JsonSerializer.Deserialize<List<Car>>(json) ?? new List<Car>();
    }

    public static void Save(List<Car> cars)
    {
        var json = JsonSerializer.Serialize(cars, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }
}