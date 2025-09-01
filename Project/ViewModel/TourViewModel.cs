using Project.Models;
using Project.ViewModel.MVVM;
using Project.Views;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Project.Loggers;
using log4net;

namespace Project.ViewModel
{
    public class TourViewModel : ViewModelBase
    {
        private static readonly ILog log = Logger.GetLogger(typeof(TourViewModel));

        public Tour _tour;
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
            try
            {
                var dialg = new AddLogView(Logs, _tour.Id, this);
                dialg.ShowDialog();
            }
            catch (Exception ex)
            {
                log.Error("Exception while opening AddLogView dialog.", ex);
            }
        }, _ => SelectedLog != null);
        public ICommand ModifyLogCommand => new RelayCommand(_ =>
        {
            try
            {
                var dialg = new ModifyTourLogView(Logs, _tour.Id, this, SelectedLog);
                dialg.ShowDialog();
            }
            catch (Exception ex)
            {
                log.Error("Exception while opening AddLogView dialog.", ex);
            }
        }, _ => SelectedLog != null);

        private void DeleteSelectedLog()
        {
            try
            {
                if (SelectedLog != null)
                {
                    App.repo.RemoveTourLog(SelectedLog);
                    _tour.Logs.Remove(SelectedLog);
                    Logs.Remove(SelectedLog);
                    ToursOC.UpdateObservable(this);
                    SelectedLog = null;
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception while deleting selected log.", ex);
            }
        }

        public TourViewModel(Tour tour)
        {
            _tour = tour ?? throw new ArgumentNullException(nameof(tour));
            Logs = new ObservableCollection<TourLog>(_tour.Logs);
            SelectedLog = Logs.FirstOrDefault();
        }
        
        public string Name { get => _tour.Name; set { _tour.Name = value; OnPropertyChanged(); } }
        public string Description { get => _tour.Description; set { _tour.Description = value; OnPropertyChanged(); } }
        public string From { get => _tour.From; set { _tour.From = value; OnPropertyChanged(); } }
        public string To { get => _tour.To; set { _tour.To = value; OnPropertyChanged(); } }
        public string TransportType { get => _tour.TransportType; set { _tour.TransportType = value; OnPropertyChanged(); } }
        public double Distance { get => _tour.Distance; set { _tour.Distance = value; OnPropertyChanged(); } }
        public double EstimatedTime { get => _tour.EstimatedTime; set { _tour.EstimatedTime = value; OnPropertyChanged(); } }
        public string DirectionsJson { get => _tour.DirectionsJson; set { _tour.DirectionsJson = value; OnPropertyChanged(); } }
        public double Popularity { get => (double)_tour.Popularity; set { _tour.Popularity = value; OnPropertyChanged(); } }
        public double ChildFriendliness { get => (double)_tour.ChildFriendliness; set { _tour.ChildFriendliness = value; OnPropertyChanged(); } }
    }
}
