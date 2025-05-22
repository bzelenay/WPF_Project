using System;
using System.Linq;
using System.Windows.Input;
using Project.Views;
using Project.ViewModel.MVVM;
using Project.Models;
using Project.BusinessLayer;
using System.Windows;

namespace Project.ViewModel
{
    public class AddTourViewModel : ViewModelBase
    {
        private readonly GeocodeService _geocodeService;
        private readonly DirectionsService _directionsService;

        public AddTourViewModel()
        {
            _name = string.Empty;
            _description = string.Empty;
            _from = string.Empty;
            _to = string.Empty;
            _transport = string.Empty;
            _distance = 0;
            _time = 0;

            _geocodeService = new GeocodeService();
            _directionsService = new DirectionsService();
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

        public ICommand AddCommand => new RelayCommand(async _ =>
        {
            var fromResult = await _geocodeService.GeocodeAddressAsync(this.From);
            var toResult = await _geocodeService.GeocodeAddressAsync(this.To);

            var fromCoords = fromResult?.Features?.FirstOrDefault()?.Geometry?.Coordinates?.ToArray();
            var toCoords = toResult?.Features?.FirstOrDefault()?.Geometry?.Coordinates?.ToArray();

            if (fromCoords == null || toCoords == null)
            {
                System.Windows.MessageBox.Show("Could not geocode one or both addresses.");
                return;
            }


            DirectionsResponse? directions = await _directionsService.GetDirectionsAsync(this.Transport, fromCoords, toCoords);

            if (directions == null || directions.Routes == null || directions.Routes.Count == 0)
            {
                MessageBox.Show("Could not retrieve directions for this route.");
                return;
            }

            // pull out what you need directly from the typed model:
            var summary = directions.Routes[0].Summary;
            var distance = summary.Distance;   // meters
            var duration = summary.Duration;   // seconds

            // …and use those values when you create your Tour:
            ToursOC.AllTours.Add(new TourViewModel(new Tour
            {
                Name = this.Name,
                Description = this.Description,
                From = this.From,
                To = this.To,
                TransportType = this.Transport,
                Distance = distance / 1000.0,  // → km
                EstimatedTime = duration / 60.0,    // → minutes
                ImagePath = ""
            }));
            Close?.Invoke();
        }, _ => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Description));
    }
}
