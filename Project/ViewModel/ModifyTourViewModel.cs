using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.ViewModel.MVVM;
using System.Windows.Input;
using System.Xml.Linq;
using Project.Loggers;
using log4net;

namespace Project.ViewModel
{
    public class ModifyTourViewModel : ViewModelBase
    {
        private static readonly ILog log = Logger.GetLogger(typeof(ModifyTourViewModel));

        private string _name;
        private string _description;
        private string _from;
        private string _to;
        private string _transport;
        private double _distance;
        private double _time;
        private TourViewModel selectedTour;
        public Action? Close { get; set; }

        public ModifyTourViewModel(TourViewModel tour)
        {
            try
            {
                selectedTour = tour;
                _name = selectedTour.Name;
                _description = selectedTour.TourDescription;
                _from = selectedTour.From;
                _to = selectedTour.To;
                _transport = selectedTour.TransportType;
                _distance = selectedTour.TourDistance;
                _time = selectedTour.EstimatedTime;
            }
            catch (Exception ex)
            {
                log.Error("Exception while initializing ModifyTourViewModel.", ex);
            }
        }
    }
}
