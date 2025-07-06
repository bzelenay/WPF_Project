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
        public double TotalDistance { get; set; } = 0;
        public double TotalTime { get; set; }
        public int Difficulty { get; set; }
        public int Rating { get; set; }




        //public string DateTime { get; set; }
        //public string Comment { get; set; }
        //public string Difficulty { get; set; }
        //public string TotalDistance { get; set; }
        //public string TotalTime { get; set; }
        //public string Rating { get; set; }
    }
}
