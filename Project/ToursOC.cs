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
                AllTours.Add(new TourViewModel(tour));
            }
        }
    }
}
