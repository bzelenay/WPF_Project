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
using System.Windows.Shapes;
using Project.Models;
using Project.ViewModel;

namespace Project.Views
{
    /// <summary>
    /// Interaktionslogik für AddLogView.xaml
    /// </summary>
    public partial class AddLogView : Window
    {
        public AddLogView(ObservableCollection<TourLog> tour, int id, TourViewModel tourviewmodel)
        {
            InitializeComponent();
            AddTourLogViewModel vm = new AddTourLogViewModel(tour, id, tourviewmodel);
            DataContext = vm;
            vm.Close += () => Close();
        }
    }
}
