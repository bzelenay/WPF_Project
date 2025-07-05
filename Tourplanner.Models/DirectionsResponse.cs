using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Project.Models.Directions
{
    public class DirectionsResponse
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("metadata")]
        public Metadata Metadata { get; set; }

        [JsonPropertyName("bbox")]
        public List<double> BBox { get; set; }

        [JsonPropertyName("features")]
        public List<Feature> Features { get; set; }
    }

    public class Metadata
    {
        [JsonPropertyName("attribution")]
        public string Attribution { get; set; }

        [JsonPropertyName("service")]
        public string Service { get; set; }

        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        [JsonPropertyName("query")]
        public Query Query { get; set; }

        [JsonPropertyName("engine")]
        public Engine Engine { get; set; }
    }

    public class Query
    {
        [JsonPropertyName("coordinates")]
        public List<List<double>> Coordinates { get; set; }

        [JsonPropertyName("profile")]
        public string Profile { get; set; }

        [JsonPropertyName("format")]
        public string Format { get; set; }
    }

    public class Engine
    {
        [JsonPropertyName("version")]
        public string Version { get; set; }

        [JsonPropertyName("build_date")]
        public string BuildDate { get; set; }

        [JsonPropertyName("graph_date")]
        public string GraphDate { get; set; }
    }

    public class Feature
    {
        [JsonPropertyName("bbox")]
        public List<double> BBox { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("properties")]
        public Properties Properties { get; set; }

        [JsonPropertyName("geometry")]
        public Geometry Geometry { get; set; }
    }

    public class Properties
    {
        [JsonPropertyName("segments")]
        public List<Segment> Segments { get; set; }

        [JsonPropertyName("summary")]
        public Summary Summary { get; set; }

        [JsonPropertyName("way_points")]
        public List<int> WayPoints { get; set; }
    }

    public class Segment
    {
        [JsonPropertyName("distance")]
        public double Distance { get; set; }

        [JsonPropertyName("duration")]
        public double Duration { get; set; }

        [JsonPropertyName("steps")]
        public List<Step> Steps { get; set; }
    }

    public class Step
    {
        [JsonPropertyName("distance")]
        public double Distance { get; set; }

        [JsonPropertyName("duration")]
        public double Duration { get; set; }

        [JsonPropertyName("type")]
        public int Type { get; set; }

        [JsonPropertyName("instruction")]
        public string Instruction { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("way_points")]
        public List<int> WayPoints { get; set; }
    }

    public class Summary
    {
        [JsonPropertyName("distance")]
        public double Distance { get; set; }

        [JsonPropertyName("duration")]
        public double Duration { get; set; }
    }

    public class Geometry
    {
        [JsonPropertyName("coordinates")]
        public List<List<double>> Coordinates { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }
    }
}