using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.ViewModel;
using Project.Models;
using TourPlanner.Db;
using Microsoft.VisualBasic;
using System.Diagnostics;

namespace Project
{
    public static class ToursOC
    {
        public static ObservableCollection<TourViewModel> AllTours = new ObservableCollection<TourViewModel> {

          
        };
        public static void AddToursToObservable()
        {
            foreach (Tour tour in App.repo.GetAllTours())
            {
                List<TourLog> los = App.repo.GetAllTourLogs(tour.Id);
                tour.Logs = los;
                if (tour.Logs.Count == 0)
                    tour.Popularity = 0;
                else if (tour.Logs.Count < 3)
                    tour.Popularity = 1;
                else if (tour.Logs.Count < 5)
                    tour.Popularity = 2;
                else if (tour.Logs.Count < 7)
                    tour.Popularity = 3;
                else if (tour.Logs.Count < 9)
                    tour.Popularity = 4;
                else
                    tour.Popularity = 5;

                if ((tour.Logs.Sum(item => item.Distance) / tour.Logs.Count) >= 16)
                    tour.ChildFriendliness = 0;
                else if ((tour.Logs.Sum(item => item.TotalTime) / tour.Logs.Count) >= 7)
                    tour.ChildFriendliness = 0;
                else if (tour.Logs.Count == 0)
                    tour.ChildFriendliness = 0;
                else
                    tour.ChildFriendliness = 10.0 - ((tour.Logs.Sum(item => item.Difficulty) / (double)tour.Logs.Count));


                    AllTours.Add(new TourViewModel(tour));
            }
        }

        public static void UpdateObservable(TourViewModel tour)
        {
                if (tour.Logs.Count == 0)
                    tour.Popularity = 0;
                else if (tour.Logs.Count < 3)
                    tour.Popularity = 1;
                else if (tour.Logs.Count < 5)
                    tour.Popularity = 2;
                else if (tour.Logs.Count < 7)
                    tour.Popularity = 3;
                else if (tour.Logs.Count < 9)
                    tour.Popularity = 4;
                else
                    tour.Popularity = 5;

                if ((tour.Logs.Sum(item => item.Distance) / tour.Logs.Count) >= 16)
                    tour.ChildFriendliness = 0;
                else if ((tour.Logs.Sum(item => item.TotalTime) / tour.Logs.Count) >= 7)
                    tour.ChildFriendliness = 0;
                else if(tour.Logs.Count == 0)
                    tour.ChildFriendliness = 0;
                else
                    tour.ChildFriendliness = 10.0 - ((tour.Logs.Sum(item => item.Difficulty) / (double)tour.Logs.Count));
            
        }
    }
}
