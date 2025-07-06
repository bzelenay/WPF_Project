using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Models
{
    [Table("Tourlogs")]
    public class TourLog
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public string Comment { get; set; } = "";
        public string DateTime { get; set; } = "";
        public double Distance { get; set; } = 0;
        public double TotalTime { get; set; }
        public int Difficulty { get; set; }
        public int Rating { get; set; }


    }
}
