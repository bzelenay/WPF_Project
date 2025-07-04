using System;
using System.IO;
using System.Linq;
using System.Windows.Input;
using Project.Models;
using Project.Models.Directions;
using Project.Models.Geocoding;

using Project.Views;
using Project.ViewModel.MVVM;
using Project.BusinessLayer;
using Project.Loggers; 
using log4net;

namespace Project.ViewModel
{
    public class AddTourViewModel : ViewModelBase
    {
        private readonly ILog log;

        private readonly GeocodeService _geocodeService;
        private readonly DirectionsService _directionsService;

        public AddTourViewModel()
        {
            log = Logger.GetLogger(typeof(AddTourViewModel)); // ✅ instance logger

            _name = string.Empty;
            _description = string.Empty;
            _from = string.Empty;
            _to = string.Empty;
            _transport = string.Empty;
            _distance = 0;
            _time = 0;

            var geoLogger = Logger.GetLogger(typeof(GeocodeService));
            var dirLogger = Logger.GetLogger(typeof(DirectionsService));

            _geocodeService = new GeocodeService(geoLogger);
            _directionsService = new DirectionsService(dirLogger);
        }

        private string _name;
        private string _description;
        private string _from;
        private string _to;
        private string _transport;
        private double _distance;
        private double _time;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }
        public string From
        {
            get => _from;
            set { _from = value; OnPropertyChanged(); }
        }
        public string To
        {
            get => _to;
            set { _to = value; OnPropertyChanged(); }
        }
        public string Transport
        {
            get => _transport;
            set { _transport = value; OnPropertyChanged(); }
        }
        public double Distance
        {
            get => _distance;
            set { _distance = value; OnPropertyChanged(); }
        }
        public double Time
        {
            get => _time;
            set { _time = value; OnPropertyChanged(); }
        }

        public Action? Close { get; set; }
        public List<string> TransportTypes { get; } = new()
        {
            "driving-car",
            "driving-hgv",
            "cycling-regular",
            "cycling-mountain",
            "cycling-road",
            "foot-walking",
            "foot-hiking",
            "wheelchair"
        };
        public ICommand AddCommand => new RelayCommand(async _ =>
        {
            try
            {
                var fromResult = await _geocodeService.GeocodeAddressAsync(this.From);
                var toResult = await _geocodeService.GeocodeAddressAsync(this.To);

                var fromCoords = fromResult?.Features?.FirstOrDefault()?.Geometry?.Coordinates?.ToArray();
                var toCoords = toResult?.Features?.FirstOrDefault()?.Geometry?.Coordinates?.ToArray();
               
                log.Debug($"From coords: {fromCoords[0]}, {fromCoords[1]}");
                log.Debug($"To coords:   {toCoords[0]}, {toCoords[1]}");


                if (fromCoords == null || toCoords == null)
                {
                    log.Error($"Could not geocode one or both addresses. From: {this.From}, To: {this.To}");
                    return;
                }

                DirectionsResponse? directions = await _directionsService.GetDirectionsAsync(this.Transport, fromCoords, toCoords);

                if (directions == null || directions.features == null || directions.features.Count == 0)
                {
                    log.Error($"Could not retrieve directions for this route. Transport: {this.Transport}, FromCoords: [{string.Join(",", fromCoords)}], ToCoords: [{string.Join(",", toCoords)}]");
                    return;
                }

                // ⬇️ Export directions to JS file for Leaflet map
                try
                {
                    string outputPath = Path.Combine("MapAssets", "directions.js");
                    Project.Helpers.MapExporter.ExportDirectionsToJs(directions, outputPath);
                }
                catch (Exception ex)
                {
                    log.Error("Failed to export directions to JS file.", ex);
                }

                var summary = directions.features[0].Properties.Summary;
                var distance = summary.Distance;
                var duration = summary.Duration;

                Tour newtour = new Tour
                {
                    Name = this.Name,
                    Description = this.Description,
                    From = this.From,
                    To = this.To,
                    TransportType = this.Transport,
                    Distance = distance / 1000.0,  // → km
                    EstimatedTime = duration / 60.0,    // → minutes
                    ImagePath = ""
                };
                ToursOC.AllTours.Add(new TourViewModel(newtour));
                App.repo.AddTour(newtour);
                Close?.Invoke();
            }
            catch (Exception ex)
            {
                log.Error("Exception while adding a new tour.", ex);
            }
        }, _ => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Description))
        {

        };
    }
}
