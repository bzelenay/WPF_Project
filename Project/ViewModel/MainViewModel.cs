using Project.Models;
using Project.ViewModel.MVVM;
using Project.ViewModel;
using Project.Views;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.RightsManagement;
using System.Windows.Input;
using Project.Loggers;
using log4net;

namespace Project.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        private static readonly ILog log = Logger.GetLogger(typeof(MainViewModel));

        public ObservableCollection<TourViewModel> Tours { get; set; }
        public ICommand DeleteTourCommand => new RelayCommand(_ => DeleteSelectedTour(), _ => SelectedTour != null);
        public ICommand AddTourCommand => new RelayCommand(_ =>
        {
            try
            {
                var dlg = new AddTourView();
                dlg.ShowDialog();
            }
            catch (Exception ex)
            {
                log.Error("Exception while opening AddTourView dialog.", ex);
            }
        });
        public ICommand ModifyTourCommand => new RelayCommand(_ =>
        {
            try
            {
                var dilg = new ModifyTourView(SelectedTour);
                dilg.ShowDialog();
            }
            catch (Exception ex)
            {
                log.Error("Exception while opening ModifyTourView dialog.", ex);
            }
        }, _ => SelectedTour != null);

        private TourViewModel selectedTour;
        public TourViewModel SelectedTour
        {
            get => selectedTour;
            set
            {
                if (selectedTour != value)
                {
                    selectedTour = value;
                    OnPropertyChanged();
                }
            }
        }
        public MainViewModel()
        {
            Tours = ToursOC.AllTours;
            SelectedTour = Tours.FirstOrDefault();
        }
        private void DeleteSelectedTour()
        {
            try
            {
                if (SelectedTour != null)
                {
                    Tours.Remove(SelectedTour);
                }
            }
            catch (Exception ex)
            {
                log.Error("Exception while deleting selected tour.", ex);
            }
        }
    }
}
