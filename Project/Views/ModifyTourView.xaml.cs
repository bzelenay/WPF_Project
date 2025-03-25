using System;
using System.Collections.Generic;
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
using Project.ViewModel;

namespace Project.Views
{
    /// <summary>
    /// Interaktionslogik für ModifyTourView.xaml
    /// </summary>
    public partial class ModifyTourView : Window
    {
        public ModifyTourView(TourViewModel tour)
        {
            InitializeComponent();
            ModifyTourViewModel mtvm = new ModifyTourViewModel(tour);
            DataContext = mtvm;
            mtvm.Close += () => Close();
        }
    }
}
