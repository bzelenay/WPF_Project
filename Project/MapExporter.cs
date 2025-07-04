using System.IO;
using System.Text.Json;
using Project.Models.Directions;

namespace Project.Helpers
{
    public static class MapExporter
    {
        public static void ExportDirectionsToJs(DirectionsResponse response, string outputPath)
        {
            var options = new JsonSerializerOptions { WriteIndented = false };
            var json = JsonSerializer.Serialize(response, options);
            File.WriteAllText(outputPath, $"var directions = {json};");
        }
    }
}