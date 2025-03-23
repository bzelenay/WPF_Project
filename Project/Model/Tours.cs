using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model
{
    public class Tour
    {
        public string Name { get; set; }
        public string TourDescription { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string TransportType { get; set; }
        public double TourDistance { get; set; }
        public TimeSpan EstimatedTime { get; set; }
        public string RouteInformation { get; set; }

        public List<TourLog> Logs { get; set; } = new List<TourLog>();
    }


    public class TourLog
    {
        public DateTime DateTime { get; set; }
        public string Comment { get; set; }
        public string Difficulty { get; set; }
        public double TotalDistance { get; set; }
        public TimeSpan TotalTime { get; set; }
        public int Rating { get; set; }
    }

}
