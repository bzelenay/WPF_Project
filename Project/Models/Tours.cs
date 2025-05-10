using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Project.Models
{
    public class Tour
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        public string TransportType { get; set; } = "";
        public double Distance { get; set; } = 0;
        public double EstimatedTime { get; set; } = 0;
        public string ImagePath { get; set; } = "";
        public double? Popularity { get; set; }
        public double? ChildFriendliness { get; set; }

        //public string Name { get; set; }
        //public string TourDescription { get; set; }
        //public string From { get; set; }
        //public string To { get; set; }
        //public string TransportType { get; set; }
        //public string TourDistance { get; set; }
        //public string EstimatedTime { get; set; }
        //public string RouteInformation { get; set; }

        public List<TourLog> Logs { get; set; } = new List<TourLog>();
    }


   

}
