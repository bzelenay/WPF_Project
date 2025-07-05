using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Project.Models.Geocoding
{
    
    public class GeocodeResponse
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("features")]
        public List<GeocodeFeature> Features { get; set; }
    }

    public class GeocodeFeature
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("geometry")]
        public GeocodeGeometry Geometry { get; set; }

        [JsonPropertyName("properties")]
        public GeocodeProperties Properties { get; set; }
    }

    public class GeocodeGeometry
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("coordinates")]
        public List<double> Coordinates { get; set; }
    }

    public class GeocodeProperties
    {
        [JsonPropertyName("label")]
        public string Label { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("region")]
        public string Region { get; set; }

        [JsonPropertyName("locality")]
        public string Locality { get; set; }

        [JsonPropertyName("street")]
        public string Street { get; set; }

        [JsonPropertyName("housenumber")]
        public string HouseNumber { get; set; }

        [JsonPropertyName("postalcode")]
        public string PostalCode { get; set; }

        // Add more fields if needed from the API response
    }

}
