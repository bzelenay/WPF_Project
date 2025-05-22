using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Models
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
