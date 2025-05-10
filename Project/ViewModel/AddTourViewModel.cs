using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Views;
using Project.ViewModel.MVVM;
using System.Windows.Input;
using Project.Models;

namespace Project.ViewModel
{
    public class AddTourViewModel : ViewModelBase
    {
        public AddTourViewModel()
        {
            _name = string.Empty;
            _description = string.Empty;
            _from = string.Empty;
            _to = string.Empty;
            _transport = string.Empty;
            _distance = 0;
            _time = 0;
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
        public double Distance
        {
            get => _distance;
            set
            {
                _distance = value;
                OnPropertyChanged();
            }
        }
        public double Time
        {
            get => _time;
            set
            {
                _time = value;
                OnPropertyChanged();
            }
        }

        public Action? Close { get; set; }

        public ICommand AddCommand => new RelayCommand(_ =>
        {
            ToursOC.AllTours.Add(
                new TourViewModel(new Tour
                {
                    Name = this.Name,
                    Description = this.Description,
                    From = this.From,
                    To = this.To,
                    TransportType = this.Transport,
                    Distance = this.Distance,
                    EstimatedTime = this.Time,
                    ImagePath = "C:\\Users\\theow\\Documents\\Informatik Technikum Sem 4\\Swen\\Project\\Project\\Images\\Placeholder.png"
                })
            );
            Close?.Invoke();
        }, _ => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Description));
    }
}
