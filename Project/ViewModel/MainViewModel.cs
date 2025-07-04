using Project.Models;
using Project.ViewModel.MVVM;
using Project.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Project.Loggers; 
using log4net;
using System.IO;

namespace Project.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ILog log;

        public ObservableCollection<TourViewModel> Tours { get; set; }

        public ICommand DeleteTourCommand => new RelayCommand(_ => DeleteSelectedTour(), _ => SelectedTour != null);

        public ICommand AddTourCommand => new RelayCommand(_ =>
        {
            try
            {
                var dlg = new AddTourView();
                dlg.ShowDialog();
            }
            catch (Exception ex)
            {
                log.Error("Exception while opening AddTourView dialog.", ex);
            }
        });

        public ICommand ModifyTourCommand => new RelayCommand(_ =>
        {
            try
            {
                var dlg = new ModifyTourView(SelectedTour);
                dlg.ShowDialog();
            }
            catch (Exception ex)
            {
                log.Error("Exception while opening ModifyTourView dialog.", ex);
            }
        }, _ => SelectedTour != null);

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
                    LoadMapForSelectedTour();
                }
            }
        }

        private Uri _mapUri;
        public Uri MapUri
        {
            get => _mapUri;
            set
            {
                _mapUri = value;
                OnPropertyChanged();
            }
        }

        private void LoadMapForSelectedTour()
        {
            try
            {
                string path = Path.GetFullPath("leaflet.html");
                if (File.Exists(path))
                {
                    MapUri = new Uri(path);
                }
                else
                {
                    log.Warn("leaflet.html not found.");
                    MapUri = null;
                }
            }
            catch (Exception ex)
            {
                log.Error("Could not load map URI.", ex);
                MapUri = null;
            }
        }

        public MainViewModel(ILog logger)
        {

            log = logger;
            log.Warn("This is a test warning from startup.");
            Tours = ToursOC.AllTours;
            SelectedTour = Tours.FirstOrDefault();
            LoadMapForSelectedTour();
        }
        public MainViewModel()
        {
            Tours = ToursOC.AllTours;
            SelectedTour = Tours.FirstOrDefault();
            LoadMapForSelectedTour();
        }

        private void DeleteSelectedTour()
        {
            try
            {
                if (SelectedTour != null)
                {
                    Tours.Remove(SelectedTour);
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception while deleting selected tour.", ex);
            }
        }
    }
}
