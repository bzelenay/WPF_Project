using Project.Model;
using Project.MVVM;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Project.ViewModel
{

    public class TourViewModel : ViewModelBase
    {
        private Tour _tour;
        public ObservableCollection<TourLog> Logs { get; set; }
        public TourViewModel(Tour tour)
        {
            _tour = tour;
            Logs = new ObservableCollection<TourLog>(_tour.Logs);
        }

        public string Name
        {
            get => _tour.Name;
            set
            {
                if (_tour.Name != value)
                {
                    _tour.Name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string General
        {
            get => _tour.General;
            set
            {
                if (_tour.General != value)
                {
                    _tour.General = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ImagePath
        {
            get => _tour.ImagePath;
            set
            {
                if (_tour.ImagePath != value)
                {
                    _tour.ImagePath = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Misc
        {
            get => _tour.Misc;
            set
            {
                if (_tour.Misc != value)
                {
                    _tour.Misc = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Length
        {
            get => _tour.Length;
            set
            {
                if (_tour.Length != value)
                {
                    _tour.Length = value;
                    OnPropertyChanged();
                }
            }
        }

        

    }
}