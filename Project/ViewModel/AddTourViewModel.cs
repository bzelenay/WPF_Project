using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Views;
using Project.MVVM;
using System.Windows.Input;
using Project.Model;

namespace Project.ViewModel
{
    public class AddTourViewModel : ViewModelBase
    {
        public Action? Close { get; set; }
        public ICommand AddCommand => new RelayCommand(_ =>
        {
        ToursOC.AllTours.Add(
            new TourViewModel(new Tour
            {
                Name = "Hi",
                TourDescription = "Ho",
                From = "He",
                To = "Hu",
                TransportType = "Ha",
                TourDistance = 12.5,
                EstimatedTime = TimeSpan.FromHours(4),
                RouteInformation = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\stadlberg.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-3), Comment = "Great weather", Difficulty = "Medium", TotalDistance = 12.5, TotalTime = TimeSpan.FromHours(4), Rating = 5 }
                }
            })
        );
            Close?.Invoke();
        });
    }
}
