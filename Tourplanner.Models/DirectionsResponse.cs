using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Models
{
    public class DirectionsResponse
    {
        public List<Route> Routes { get; set; }
    }

    public class Route
    {
        public Summary Summary { get; set; }
        public Geometry Geometry { get; set; }
    }

    public class Summary
    {
        public double Distance { get; set; }      //  meters
        public double Duration { get; set; }      // seconds
    }

    public class Geometry
    {
        public string Type { get; set; }     
        public List<List<double>> Coordinates { get; set; } 
    }
}
