using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.MVVM;
using System.Windows.Input;
using System.Xml.Linq;

namespace Project.ViewModel
{
    public class ModifyTourViewModel : ViewModelBase
    {
        private string _name;
        private string _description;
        private string _from;
        private string _to;
        private string _transport;
        private string _distance;
        private string _time;
        private TourViewModel selectedTour;
        public Action? Close { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }
        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
            }
        }
        public string From
        {
            get => _from;
            set
            {
                _from = value;
                OnPropertyChanged();
            }
        }
        public string To
        {
            get => _to;
            set
            {
                _to = value;
                OnPropertyChanged();
            }
        }
        public string Transport
        {
            get => _transport;
            set
            {
                _transport = value;
                OnPropertyChanged();
            }
        }
        public string Distance
        {
            get => _distance;
            set
            {
                _distance = value;
                OnPropertyChanged();
            }
        }
        public string Time
        {
            get => _time;
            set
            {
                _time = value;
                OnPropertyChanged();
            }
        }

        public ModifyTourViewModel(TourViewModel tour) {
            selectedTour = tour;
            _name = selectedTour.Name;
            _description = selectedTour.TourDescription;
            _from = selectedTour.From;
            _to = selectedTour.To;
            _transport = selectedTour.TransportType;
            _distance = selectedTour.TourDistance;
            _time = selectedTour.EstimatedTime;
        }

        public ICommand ModifyCommand => new RelayCommand(_ =>
        {
            selectedTour.Name = Name;
            selectedTour.TourDescription = Description;
            selectedTour.From = From;
            selectedTour.To = To;
            selectedTour.TransportType = Transport;
            selectedTour.TourDistance = Distance;
            selectedTour.EstimatedTime = Time;
            Close?.Invoke();
        }, _ => Name != string.Empty && Description != string.Empty);
    }
}
