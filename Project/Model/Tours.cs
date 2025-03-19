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
        public string General { get; set; }
        public string ImagePath { get; set; }
        public string Misc { get; set; }
        public double Length { get; set; }

        
        public List<TourLog> Logs { get; set; } = new List<TourLog>();
    }

    public class TourLog
    {
        public DateTime Date { get; set; }
        public TimeSpan Duration { get; set; }
        public double Distance { get; set; }

    }
}
