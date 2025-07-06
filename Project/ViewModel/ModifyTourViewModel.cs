using System;
using System.Windows.Input;
using Project.ViewModel.MVVM;
using Project.Loggers;
using log4net;

namespace Project.ViewModel
{
    public class ModifyTourViewModel : ViewModelBase
    {
        private static readonly ILog log = Logger.GetLogger(typeof(ModifyTourViewModel));

        private string _name;
        private string _description;
        private TourViewModel selectedTour;
        public Action? Close { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ModifyCommand => new RelayCommand(_ =>
        {
            try
            {
                selectedTour.Name = this.Name;
                selectedTour.Description = this.Description;
                Close?.Invoke();
            }
            catch (Exception ex)
            {
                log.Error("Exception while modifying the tour.", ex);
            }
        }, _ => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Description));

        public ModifyTourViewModel(TourViewModel tour)
        {
            try
            {
                selectedTour = tour;
                _name = selectedTour.Name;
                _description = selectedTour.Description;
            }
            catch (Exception ex)
            {
                log.Error("Exception while initializing ModifyTourViewModel.", ex);
            }
        }
    }
}
