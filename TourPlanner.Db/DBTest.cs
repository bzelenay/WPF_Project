using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Models;
using TourPlanner.Db;
/*
Config configuration = new Config();
Repository repo = new Repository(configuration);
Tour tour1 = new Tour
{
    Name = "StadlbergDB",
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
};
//repo.AddTour(tour1);

Tour tour2 = new Tour
{
    Name = "RaxDB",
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
};
//repo.AddTour(tour2);
TourLog lo = new TourLog { DateTime = DateTime.Now.AddDays(-7).ToString(), Comment = "Foggy start got worse.", Difficulty = 10, TotalDistance = 9.0, TotalTime = 3, Rating = 4 };

List < Tour > tours = repo.GetAllTours();
Console.WriteLine(tours.Count);
foreach (Tour toour in tours)
{
    repo.AddTourLog(lo, toour.Id);
    List<TourLog> los = repo.GetAllTourLogs(toour.Id);
    Console.WriteLine(los.Count);
    //repo.RemoveTour(toour);
}
*/
