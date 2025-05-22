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

namespace Project.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<TourViewModel> Tours { get; set; }
        public ICommand DeleteTourCommand => new RelayCommand(_ => DeleteSelectedTour(), _ => SelectedTour != null);
        public ICommand AddTourCommand => new RelayCommand(_ =>
        {
            var dlg = new AddTourView();
            dlg.ShowDialog();            // should be changed
        });
        public ICommand ModifyTourCommand => new RelayCommand(_ =>
        {
            var dilg = new ModifyTourView(SelectedTour);        
            dilg.ShowDialog()  ;        // should be changed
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


            // Beispieldaten erstellen in ToursOC
            Tours = ToursOC.AllTours;

            SelectedTour = Tours.FirstOrDefault();

        }
        private void DeleteSelectedTour()
        {
            if (SelectedTour != null)
            {
                Tours.Remove(SelectedTour);
            }
        }


    }

}



