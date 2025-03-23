using Project.Model;
using Project.MVVM;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Project.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<TourViewModel> Tours { get; set; }

        public ICommand DeleteTourCommand => new RelayCommand(_ => DeleteSelectedTour(), _ => SelectedTour != null);

        
        private TourViewModel selectedTour;
        public TourViewModel SelectedTour
        {
            get => selectedTour;
            set
            {
                if (selectedTour != value)
                {
                    selectedTour = value;
                    OnPropertyChanged();
                }
            }
        }   
        public MainViewModel()
        {


            // Beispieldaten erstellen
        Tours = new ObservableCollection<TourViewModel>
        {
            new TourViewModel(new Tour {
                Name = "Stadlberg",
                TourDescription = "Beautiful alpine hiking trail in Lower Austria.",
                From = "Vienna",
                To = "Stadlberg",
                TransportType = "Hiking",
                TourDistance = 12.5,
                EstimatedTime = TimeSpan.FromHours(4),
                RouteInformation = "C:\\Images\\stadlberg_map.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-3), Comment = "Great weather", Difficulty = "Medium", TotalDistance = 12.5, TotalTime = TimeSpan.FromHours(4), Rating = 5 }
                }
            }),
            new TourViewModel(new Tour {
                Name = "Rax",
                TourDescription = "Popular mountain trail with cable car access.",
                From = "Reichenau",
                To = "Rax Plateau",
                TransportType = "Hiking and cable car",
                TourDistance = 9.0,
                EstimatedTime = TimeSpan.FromHours(3),
                RouteInformation = "C:\\Images\\rax_map.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-7), Comment = "Foggy start but cleared up.", Difficulty = "Easy", TotalDistance = 9.0, TotalTime = TimeSpan.FromHours(3), Rating = 4 }
                }
            }),
            new TourViewModel(new Tour {
                Name = "Dopplerhütte",
                TourDescription = "Cycling route through forest paths.",
                From = "Vienna",
                To = "Dopplerhütte",
                TransportType = "Cycling",
                TourDistance = 22.0,
                EstimatedTime = TimeSpan.FromHours(2),
                RouteInformation = "C:\\Images\\dopplerhuette_map.png",
                Logs = new List<TourLog>
                {
                    new TourLog { DateTime = DateTime.Now.AddDays(-2), Comment = "Challenging uphill", Difficulty = "Hard", TotalDistance = 22.0, TotalTime = TimeSpan.FromHours(2), Rating = 5 },
                    new TourLog { DateTime = DateTime.Now.AddDays(-1), Comment = "Quick ride!", Difficulty = "Medium", TotalDistance = 22.0, TotalTime = TimeSpan.FromHours(1.5), Rating = 4 }
                }
            })
        };


            SelectedTour = Tours.FirstOrDefault();

        }
        private void DeleteSelectedTour()
        {
            if (SelectedTour != null)
            {
                Tours.Remove(SelectedTour);
            }
        }


    }
}

