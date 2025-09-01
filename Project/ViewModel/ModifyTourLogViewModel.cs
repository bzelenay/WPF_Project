using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.ViewModel.MVVM;
using System.Windows.Input;
using Project.Models;
using System.Collections.ObjectModel;
using Project.Loggers;
using log4net;
using System.Diagnostics;

namespace Project.ViewModel
{
    public class ModifyTourLogViewModel : ViewModelBase
    {
        private static readonly ILog log = Logger.GetLogger(typeof(AddTourLogViewModel));

        ObservableCollection<TourLog> tour;
        private string _dateTime;
        private string _comment;
        private int _difficulty;
        private double _distance;
        private double _totalTime;
        private int _rating;
        private int id;
        private TourViewModel tvm { get; set; }
        private TourLog tl { get; set; }

        public ModifyTourLogViewModel(ObservableCollection<TourLog> tour, int Id, TourViewModel tourviewmodel, TourLog tourlog)
        {
            tvm = tourviewmodel;
            this.tour = tour;
            tl = tourlog;
            _dateTime = tourlog.DateTime;
            _comment = tourlog.Comment;
            _difficulty = tourlog.Difficulty;
            _distance = tourlog.Distance;
            _totalTime = tourlog.TotalTime;
            _rating = tourlog.Rating;
            id = Id;
        }
        public Action? Close { get; set; }
        public ICommand ModifyCommand => new RelayCommand(_ =>
        {
            try
            {
                TourLog log = new TourLog
                {
                    DateTime = this.DateTime,
                    Comment = this.Comment,
                    Difficulty = this.Difficulty,
                    Distance = this.Distance,
                    TotalTime = this.TotalTime,
                    Rating = this.Rating
                };
                tl.DateTime = this.DateTime;
                tl.Comment = this.Comment;
                tl.Difficulty = this.Difficulty;
                tl.Distance = this.Distance;
                tl.TotalTime = this.TotalTime;
                tl.Rating = this.Rating;
                App.repo.UpdateTourLog(tl, id);             
                ToursOC.UpdateObservable(tvm);
                Close?.Invoke();
            }
            catch (Exception ex)
            {
                log.Error("Exception while adding a TourLog.", ex);
            }
        }, _ => Comment != string.Empty && DateTime != string.Empty && TotalTime != 0);

        public string DateTime
        {
            get => _dateTime;
            set
            {
                _dateTime = value;
                OnPropertyChanged();
            }
        }
        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged();
            }
        }
        public int Difficulty
        {
            get => _difficulty;
            set
            {
                _difficulty = value;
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
        public double TotalTime
        {
            get => _totalTime;
            set
            {
                _totalTime = value;
                OnPropertyChanged();
            }
        }
        public int Rating
        {
            get => _rating;
            set
            {
                _rating = value;
                OnPropertyChanged();
            }
        }
    }
}

