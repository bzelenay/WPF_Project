using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.ViewModel;
using Project.Models;

namespace Project
{
    public static class ToursOC
    {
        public static ObservableCollection<TourViewModel> AllTours = new ObservableCollection<TourViewModel> {
            new TourViewModel(new Tour {
                Name = "Stadlberg",
                Description = "Beautiful alpine hiking trail in Lower Austria.",
                From = "Vienna",
                To = "Stadlberg",
                TransportType = "Hiking",
                Distance = 12.5,
                EstimatedTime = 4,
                ImagePath = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\stadlberg.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-3).ToString(), Comment = "Great weather", Difficulty = 4, TotalDistance = 12, TotalTime = 4.5, Rating = 5 }
                }
            }),
            new TourViewModel(new Tour {
                Name = "Rax",
                Description = "Popular mountain trail with cable car access.",
                From = "Reichenau",
                To = "Rax Plateau",
                TransportType = "Hiking and cable car",
                Distance = 9.0,
                EstimatedTime = 3,
                ImagePath = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\rax.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-7).ToString(), Comment = "Foggy start but cleared up.", Difficulty = 3, TotalDistance = 9.0, TotalTime =3, Rating = 4 }
                }
            })
          
        };
    }
}
