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
                 General = "Info zum Stadlberg",
                 ImagePath = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\stadlberg.png",
                 Misc = "Weitere Infos",
                 Length = 5.0,
                 Logs = new List<TourLog>
                 {
                     new TourLog { Date = DateTime.Now.AddDays(-1), Duration = TimeSpan.FromHours(1), Distance = 2.0 }
                 }
             }),
             new TourViewModel(new Tour {
                 Name = "Rax",
                 General = "Info zur Rax",
                 ImagePath = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\rax.png",
                 Misc = "Weitere Infos",
                 Length = 7.0,
                 Logs = new List<TourLog>
                 {
                     new TourLog { Date = DateTime.Now.AddDays(-1), Duration = TimeSpan.FromHours(1), Distance = 3.0 }
                 }
             }),
             new TourViewModel(new Tour {
                 Name = "Dopplerhütte",
                 General = "Info zur Dopplerhütte",
                 ImagePath = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\dopplerhuette.png",
                 Misc = "Weitere Infos",
                 Length = 3.5,
                 Logs = new List<TourLog>
                 {
                     new TourLog { Date = DateTime.Now.AddDays(-1), Duration = TimeSpan.FromHours(1), Distance = 22.0 },
                     new TourLog { Date = DateTime.Now.AddDays(-1), Duration = TimeSpan.FromHours(1), Distance = 1.0 }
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
                SelectedTour = Tours.FirstOrDefault();
            }
        }


    }
}

