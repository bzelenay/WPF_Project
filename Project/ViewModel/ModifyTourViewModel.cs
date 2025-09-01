using System;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Input;
using log4net;
using Project.BusinessLayer;
using Project.Loggers;
using Project.Models;
using Project.Models.Directions;
using Project.ViewModel.MVVM;

namespace Project.ViewModel
{
    public class ModifyTourViewModel : ViewModelBase
    {
        /*private static readonly ILog log = Logger.GetLogger(typeof(ModifyTourViewModel));

        private string _name;
        private string _description;
        private string _from;
        private string _to;
        private string _transport;
        private double _distance;
        private double _time;
        private TourViewModel selectedTour;
        public Action? Close { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }
        public string From
        {
            get => _from;
            set
            {
                if (_from != value)
                {
                    _from = value;
                    OnPropertyChanged();
                }
            }
        }
        public string To
        {
            get => _to;
            set
            {
                if (_to != value)
                {
                    _to = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Transport
        {
            get => _transport;
            set
            {
                if (_transport != value)
                {
                    _transport = value;
                    OnPropertyChanged();
                }
            }
        }
        public double Distance
        {
            get => _distance;
            set
            {
                if (_distance != value)
                {
                    _distance = value;
                    OnPropertyChanged();
                }
            }
        }
        public double Time
        {
            get => _time;
            set
            {
                if (_time != value)
                {
                    _time = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ModifyCommand => new RelayCommand(_ =>
        {
            try
            {
                selectedTour.Name = this.Name;
                selectedTour.Description = this.Description;
                selectedTour.From = this.From;
                selectedTour.To = this.To;
                selectedTour.TransportType = this.Transport;
                selectedTour.Distance = this.Distance;
                selectedTour.EstimatedTime = this.Time;
                Close?.Invoke();
            }
            catch (Exception ex)
            {
                log.Error("Exception while modifying the tour.", ex);
            }
        }, _ => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Description));

        public ModifyTourViewModel(TourViewModel tour)
        {
            try
            {
                selectedTour = tour;
                _name = selectedTour.Name;
                _description = selectedTour.Description;
                _from = selectedTour.From;
                _to = selectedTour.To;
                _transport = selectedTour.TransportType;
                _distance = selectedTour.Distance;
                _time = selectedTour.EstimatedTime;
            }
            catch (Exception ex)
            {
                log.Error("Exception while initializing ModifyTourViewModel.", ex);
            }
        }*/
        private readonly ILog log;

        private readonly IGeocodeService _geocodeService;
        private readonly IDirectionsService _directionsService;

        public ModifyTourViewModel(TourViewModel tvm)
        {
            log = Logger.GetLogger(typeof(ModifyTourViewModel));

            selectedTour = tvm;
            _name = selectedTour.Name;
            _description = selectedTour.Description;
            _from = selectedTour.From;
            _to = selectedTour.To;
            _transport = selectedTour.TransportType;
            _distance = selectedTour.Distance;
            _time = selectedTour.EstimatedTime;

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
        private TourViewModel selectedTour;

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
        public ICommand ModifyCommand => new RelayCommand(async _ =>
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
                log.Debug($"From coords: {fromCoords[0]}, {fromCoords[1]}");
                log.Debug($"To coords:   {toCoords[0]}, {toCoords[1]}");

                DirectionsResponse? directions = await _directionsService.GetDirectionsAsync(this.Transport, fromCoords, toCoords);

                if (directions == null || directions.Features == null || directions.Features.Count == 0)
                {
                    log.Error($"Could not retrieve directions for this route. Transport: {this.Transport}, FromCoords: [{string.Join(",", fromCoords)}], ToCoords: [{string.Join(",", toCoords)}]");
                    return;
                }



                var summary = directions.Features[0].Properties.Summary;
                var distance = summary.Distance;
                var duration = summary.Duration;

                Tour newtour = new Tour
                {
                    Id = selectedTour._tour.Id,
                    Name = this.Name,
                    Description = this.Description,
                    From = this.From,
                    To = this.To,
                    TransportType = this.Transport,
                    Distance = Math.Round(distance / 1000, 3),        // km
                    EstimatedTime = Math.Round(duration / 60, 2),     //  minutes
                    DirectionsJson = JsonSerializer.Serialize(directions)

                };
                selectedTour.Name = this.Name;
                selectedTour.Description = this.Description;
                selectedTour.From = this.From;
                selectedTour.To = this.To;
                selectedTour.TransportType = this.Transport;
                selectedTour.Distance = Math.Round(distance / 1000, 3);
                selectedTour.EstimatedTime = Math.Round(duration / 60, 2);
                selectedTour.DirectionsJson = JsonSerializer.Serialize(directions);
                App.repo.UpdateTour(newtour);
                Close?.Invoke();
            }
            catch (Exception ex)
            {
                log.Error("Exception while adding a new tour.", ex);
            }
        }, _ => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Description) && !string.IsNullOrWhiteSpace(From) && !string.IsNullOrWhiteSpace(To) && !string.IsNullOrWhiteSpace(Transport))
        {

        };
    }
}
