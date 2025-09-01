using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Project.Models;
using Project.ViewModel;

namespace Project.Views
{
    /// <summary>
    /// Interaktionslogik für ModifyTourLogView.xaml
    /// </summary>
    public partial class ModifyTourLogView : Window
    {
        public ModifyTourLogView(ObservableCollection<TourLog> tour, int id, TourViewModel tourviewmodel, TourLog tourlog)
        {
            InitializeComponent();
            ModifyTourLogViewModel vm = new ModifyTourLogViewModel(tour, id, tourviewmodel, tourlog);
            DataContext = vm;
            vm.Close += () => Close();
        }
    }
    
}
