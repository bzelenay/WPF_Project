using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Project.Models
{
    [Table("Tours")]
    public class Tour
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        public string TransportType { get; set; } = ""; // foot-walking, cycling-road, driving-car    enum?
        public double Distance { get; set; } = 0;
        public double EstimatedTime { get; set; } = 0;
        public string ImagePath { get; set; } = "";
        public double? Popularity { get; set; } = 0;
        public double? ChildFriendliness { get; set; } = 0;

        public string? DirectionsJson { get; set; }

        public List<TourLog> Logs { get; set; } = new List<TourLog>();
    }




}
