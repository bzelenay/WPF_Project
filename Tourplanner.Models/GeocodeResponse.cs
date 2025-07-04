namespace Project.Models.Geocoding
{
    public class GeocodeResponse
    {
        public List<Feature> Features { get; set; }
    }

    public class Feature
    {
        public GeocodeGeometry Geometry { get; set; }
        public Properties Properties { get; set; }
    }

    public class GeocodeGeometry
    {
        public List<double> Coordinates { get; set; }
    }

    public class Properties
    {
        public string Label { get; set; }
    }
}
