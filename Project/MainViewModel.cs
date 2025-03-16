using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Project
{
    public class MainViewModel  : INotifyPropertyChanged
    {
        public Dictionary<string, ICommand> Routes { get; set; }
        private string _output = "";
        public string Output
        {
            get => _output;
            set
            {
                _output = value;
                OnPropertyChanged(nameof(Output));
            }
        }

        public MainViewModel()
        {
            Routes = new Dictionary<string, ICommand>();
            Routes.Add("Rax", new RelayCommand(() => Output = "This Route sucks!"));
            Routes.Add("Stadlberg", new RelayCommand(() => Output = "This Route sucks not !"));
            Routes.Add("Dopplerhütte", new RelayCommand(() => Output = "This Route sucks a lot!"));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
