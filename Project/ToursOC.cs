using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.ViewModel;
using Project.Model;

namespace Project
{
    public static class ToursOC
    {
        public static ObservableCollection<TourViewModel> AllTours = new ObservableCollection<TourViewModel> {
            new TourViewModel(new Tour {
                Name = "Stadlberg",
                TourDescription = "Beautiful alpine hiking trail in Lower Austria.",
                From = "Vienna",
                To = "Stadlberg",
                TransportType = "Hiking",
                TourDistance = "12.5",
                EstimatedTime = "4 Hours",
                RouteInformation = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\stadlberg.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-3).ToString(), Comment = "Great weather", Difficulty = "Medium", TotalDistance = "12.5", TotalTime = TimeSpan.FromHours(4).ToString(), Rating = "5" }
                }
            }),
            new TourViewModel(new Tour {
                Name = "Rax",
                TourDescription = "Popular mountain trail with cable car access.",
                From = "Reichenau",
                To = "Rax Plateau",
                TransportType = "Hiking and cable car",
                TourDistance = "9.0",
                EstimatedTime = "3 Hours",
                RouteInformation = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\rax.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-7).ToString(), Comment = "Foggy start but cleared up.", Difficulty = "Easy", TotalDistance = "9.0", TotalTime = TimeSpan.FromHours(3).ToString(), Rating = "4" }
                }
            }),
            new TourViewModel(new Tour {
                Name = "Dopplerhütte",
                TourDescription = "Cycling route through forest paths.",
                From = "Vienna",
                To = "Dopplerhütte",
                TransportType = "Cycling",
                TourDistance = "22.0",
                EstimatedTime = "2 Hours",
                RouteInformation = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\dopplerhuette.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-2).ToString(), Comment = "Challenging uphill", Difficulty = "Hard", TotalDistance = "22.0", TotalTime = TimeSpan.FromHours(2).ToString(), Rating = "5" },
                    new TourLog { DateTime = DateTime.Now.AddDays(-1).ToString(), Comment = "Quick ride!", Difficulty = "Medium", TotalDistance = "22.0", TotalTime = TimeSpan.FromHours(1.5).ToString(), Rating = "4" }
                }
            })
        };
    }
}
