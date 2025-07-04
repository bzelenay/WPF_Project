using Project.ViewModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Project.Loggers;
using log4net;
using System.Collections.ObjectModel;

namespace Project
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var logger = Logger.GetLogger(typeof(MainViewModel));
            DataContext = new MainViewModel(logger);
            
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        // public event PropertyChangedEventHandler? PropertyChanged;
        private Point _dragStartPoint;

        private void ListBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null);
        }

        private void ListBox_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            Point mousePos = e.GetPosition(null);
            Vector diff = _dragStartPoint - mousePos;

            if (e.LeftButton == MouseButtonState.Pressed &&
                (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                 Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance))
            {
                // Get the dragged item
                ListBox listBox = sender as ListBox;
                object data = listBox.SelectedItem;
                if (data != null)
                {
                    DragDrop.DoDragDrop(listBox, data, DragDropEffects.Move);
                }
            }
        }

        private void ListBox_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TourViewModel)))
            {
                var droppedData = e.Data.GetData(typeof(TourViewModel)) as TourViewModel;
                var target = ((ListBox)sender).InputHitTest(e.GetPosition((ListBox)sender)) as FrameworkElement;
                var targetData = target?.DataContext as TourViewModel;

                if (droppedData != null && targetData != null && droppedData != targetData)
                {
                    var items = (ObservableCollection<TourViewModel>)((ListBox)sender).ItemsSource;

                    int oldIndex = items.IndexOf(droppedData);
                    int newIndex = items.IndexOf(targetData);

                    if (oldIndex >= 0 && newIndex >= 0)
                    {
                        items.Move(oldIndex, newIndex);
                    }
                }
            }
        }
    }

}