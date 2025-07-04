using System.Collections.Generic;

namespace Project.Models.Directions
{
    public class DirectionsResponse
    {
        public List<double> bbox { get; set; } 
        public List<Feature> features { get; set; }
    }

    public class Feature
    {
        public Geometry Geometry { get; set; }
        public Properties Properties { get; set; }
    }

    public class Properties
    {
        public Summary Summary { get; set; }
    }

    public class Summary
    {
        public double Distance { get; set; }
        public double Duration { get; set; }
    }

    public class Geometry
    {
        public string Type { get; set; }
        public List<List<double>> Coordinates { get; set; }
    }
}
