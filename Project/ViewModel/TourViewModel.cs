using Project.Models;
using Project.ViewModel.MVVM;
using Project.Views;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Project.ViewModel
{

    public class TourViewModel : ViewModelBase
    {
        private Tour _tour;
        public ObservableCollection<TourLog> Logs { get; set; }

        private TourLog selectedLog;
        public TourLog SelectedLog
        {
            get => selectedLog;
            set
            {
                if (selectedLog != value)
                {
                    selectedLog = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand DeleteLogCommand => new RelayCommand(_ => DeleteSelectedLog(), _ => SelectedLog != null);
        public ICommand AddLogCommand => new RelayCommand(_ =>
        {
            var dialg = new AddLogView(Logs);       // dont use this, somehow with navigator
            dialg.ShowDialog();                     // just some minus points bc mvvm rules 
        });

        private void DeleteSelectedLog()
        {
            if (SelectedLog != null)
            {
                _tour.Logs.Remove(SelectedLog);
                Logs.Remove(SelectedLog);
                SelectedLog = null;
            }
        }

        public TourViewModel(Tour tour)
        {
            _tour = tour ?? throw new ArgumentNullException(nameof(tour));
            Logs = new ObservableCollection<TourLog>(_tour.Logs);
            SelectedLog = Logs.FirstOrDefault();
        }

        public string Name { get => _tour.Name; set { _tour.Name = value; OnPropertyChanged(); } }
        public string TourDescription { get => _tour.Description; set { _tour.Description = value; OnPropertyChanged(); } }
        public string From { get => _tour.From; set { _tour.From = value; OnPropertyChanged(); } }
        public string To { get => _tour.To; set { _tour.To = value; OnPropertyChanged(); } }
        public string TransportType { get => _tour.TransportType; set { _tour.TransportType = value; OnPropertyChanged(); } }
        public double TourDistance { get => _tour.Distance; set { _tour.Distance = value; OnPropertyChanged(); } }
        public double EstimatedTime { get => _tour.EstimatedTime; set { _tour.EstimatedTime = value; OnPropertyChanged(); } }
        public string ImagePath { get => _tour.ImagePath; set { _tour.ImagePath = value; OnPropertyChanged(); } }
    }
}

