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
    /// Interaktionslogik für AddTourView.xaml
    /// </summary>
    public partial class AddTourView : Window
    {
        public AddTourView()
        {
            InitializeComponent();
            AddTourViewModel atvm = new AddTourViewModel();
            DataContext = atvm;
            atvm.Close += () => Close();
        }
    }
}
