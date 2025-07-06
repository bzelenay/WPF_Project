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
using TourPlanner.BusinessLayer;
using TourPlanner.Db;
using System.Text.Json;
using TourPlanner.BusinessLayer.ExportAndImport;

namespace Project.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ILog log;
        private readonly ITourExportService _tourExportService;
        private readonly IRepository _repository;

        public ObservableCollection<TourViewModel> Tours { get; set; }

        public ICommand DeleteTourCommand => new RelayCommand(_ => DeleteSelectedTour(), _ => SelectedTour != null);
        public ICommand ReportAllTourCommand => new RelayCommand(_ => {
            List<Tour> AllTours = new List<Tour>();
            foreach (TourViewModel t in Tours)
            {
                AllTours.Add(t._tour);
            }
            ReportGenerating.GenerateReportAll(AllTours);
        });

        public ICommand GenerateReportOneTourCommand => new RelayCommand(_ => {
            ReportGenerating.GenerateReportOne(SelectedTour._tour, SelectedTour._tour.Logs);
        }, _ => SelectedTour != null);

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

        public ICommand ExportTourCommand => new RelayCommand(_ => ExportSelectedTour(), _ => SelectedTour != null);

        private TourViewModel selectedTour;
        public TourViewModel SelectedTour
        {
            get => selectedTour;
            set
            {
                if (selectedTour != value)
                {
                    selectedTour = value;
                    log.Debug($"SelectedTour changed to {selectedTour?.Name}");
                    OnPropertyChanged();
                    WriteDirectionsJsFromTour(selectedTour);
                    LoadMapForSelectedTour();
                }
                else
                {
                    log.Debug("SelectedTour set to same value, no action taken.");
                }
            }
        }

        private void WriteDirectionsJsFromTour(TourViewModel tourVm)
        {
            if (tourVm?.DirectionsJson != null)
            {
                log.Debug($"Writing directions.js for tour {tourVm.Name}");
                string outputPath = Path.Combine("MapAssets", "directions.js");
                File.WriteAllText(outputPath, $"var directions = {tourVm.DirectionsJson};");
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
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string filePath = Path.Combine(appDir, "MapAssets", "leaflet.html");
                string fileUrl = "file:///" + filePath.Replace("\\", "/") + "?" + DateTime.Now.Ticks;
                MapUri = new Uri(fileUrl);
                log.Debug($"Map loaded from {filePath}");
            }
            catch (Exception ex)
            {
                log.Error("Could not set map URI.", ex);
            }
        }

        public MainViewModel(ILog logger)
        {
            log = logger;
            _repository = App.repo;
            _tourExportService = new TourExportService(_repository);
            Tours = ToursOC.AllTours;
            ToursOC.AddToursToObservable();
            SelectedTour = Tours.FirstOrDefault();
            LoadMapForSelectedTour();
        }

        private void DeleteSelectedTour()
        {
            try
            {
                if (SelectedTour != null)
                {
                    App.repo.RemoveAllTourLogs(SelectedTour._tour);
                    App.repo.RemoveTour(SelectedTour._tour);
                    Tours.Remove(SelectedTour);
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception while deleting selected tour.", ex);
            }
        }

        private void ExportSelectedTour()
        {
            try
            {
                var tourJson = _tourExportService.GetTourJson(SelectedTour._tour.Id);
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TourJSON");
                Directory.CreateDirectory(directory);
                string filePath = Path.Combine(directory, $"Tour_{SelectedTour._tour.Id}_{DateTime.Now:yyyyMMddHHmmss}.json");
                File.WriteAllText(filePath, tourJson);
                System.Windows.MessageBox.Show("Tour exported successfully!", "Export", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                log.Error("Exception while exporting selected tour.", ex);
                System.Windows.MessageBox.Show("Failed to export tour.", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }
    }
}
