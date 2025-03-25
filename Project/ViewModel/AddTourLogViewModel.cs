using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.MVVM;
using System.Windows.Input;
using Project.Model;
using System.Collections.ObjectModel;

namespace Project.ViewModel
{
    public class AddTourLogViewModel : ViewModelBase
    {
        ObservableCollection<TourLog> tour;
        private string _dateTime;
        private string _comment;
        private string _difficulty;
        private string _distance;
        private string _totalTime;
        private string _rating;
        public AddTourLogViewModel(ObservableCollection<TourLog> tour)
        {
            this.tour = tour;
            _dateTime = string.Empty;
            _comment = string.Empty;
            _difficulty = string.Empty;
            _distance = string.Empty;
            _totalTime = string.Empty;
            _rating = string.Empty;
        }
        public Action? Close { get; set; }
        public ICommand AddCommand => new RelayCommand(_ =>
        {
            tour.Add(new TourLog{
                DateTime = this.DateTime,
                Comment = this.Comment,
                Difficulty = this.Difficulty,
                TotalDistance = this.Distance,
                TotalTime = this.TotalTime,
                Rating = this.Rating
            });
            Close?.Invoke();
        }, _ => Rating != string.Empty && Comment != string.Empty);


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
        public string Difficulty
        {
            get => _difficulty;
            set
            {
                _difficulty = value;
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
        public string TotalTime
        {
            get => _totalTime;
            set
            {
                _totalTime = value;
                OnPropertyChanged();
            }
        }
        public string Rating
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
