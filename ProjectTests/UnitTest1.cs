using Project.ViewModel;
using Project.Loggers;
using TourPlanner.BusinessLayer;
namespace ProjectTests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void CannotExecuteModifyButton()
        {
            var logger = Logger.GetLogger(typeof(MainViewModel));
            MainViewModel mainViewModel = new MainViewModel(logger);
            mainViewModel.SelectedTour = null;

            bool canExecute = mainViewModel.ModifyTourCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }

        /*[Test]
        public void DeleteTour()
        {
            MainViewModel mainViewModel = new();
            int lengthBefore = mainViewModel.Tours.Count;

            mainViewModel.DeleteTourCommand.Execute(null);

            Assert.That(lengthBefore - 1, Is.EqualTo(mainViewModel.Tours.Count));

        }

        [Test]
        public void DeleteTourLog()
        {
            MainViewModel mainViewModel = new();
            int lengthBefore = mainViewModel.SelectedTour.Logs.Count;

            mainViewModel.SelectedTour.DeleteLogCommand.Execute(null);

            Assert.That(lengthBefore - 1, Is.EqualTo(mainViewModel.SelectedTour.Logs.Count));

        }*/

        [Test]
        public void CannotExecuteDeleteButton()
        {
            var logger = Logger.GetLogger(typeof(MainViewModel));
            MainViewModel mainViewModel = new MainViewModel(logger);
            mainViewModel.SelectedTour = null;

            bool canExecute = mainViewModel.DeleteTourCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }

        [Test]
        public void CannotExecuteSmallReportButton()
        {
            var logger = Logger.GetLogger(typeof(MainViewModel));
            MainViewModel mainViewModel = new MainViewModel(logger);
            mainViewModel.SelectedTour = null;

            bool canExecute = mainViewModel.GenerateReportOneTourCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourNameMissing()
        {
            AddTourViewModel mainViewModel = new AddTourViewModel();
            mainViewModel.Name = string.Empty;
            mainViewModel.Description = "a description";
            mainViewModel.From = "Vienna";
            mainViewModel.To = "Tulln";
            mainViewModel.Transport = "driving-car";

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourDescriptionMissing()
        {
            AddTourViewModel mainViewModel = new AddTourViewModel();
            mainViewModel.Name = "a tour";
            mainViewModel.Description = string.Empty;
            mainViewModel.From = "Vienna";
            mainViewModel.To = "Tulln";
            mainViewModel.Transport = "driving-car";

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourFromMissing()
        {
            AddTourViewModel mainViewModel = new AddTourViewModel();
            mainViewModel.Name = "a tour";
            mainViewModel.Description = "something";
            mainViewModel.From = string.Empty;
            mainViewModel.To = "Tulln";
            mainViewModel.Transport = "driving-car";

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourToMissing()
        {
            AddTourViewModel mainViewModel = new AddTourViewModel();
            mainViewModel.Name = "a tour";
            mainViewModel.Description = "something";
            mainViewModel.From = "Vienna";
            mainViewModel.To = string.Empty;
            mainViewModel.Transport = "driving-car";

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourTransportMissing()
        {
            AddTourViewModel mainViewModel = new AddTourViewModel();
            mainViewModel.Name = "a tour";
            mainViewModel.Description = "something";
            mainViewModel.From = "Vienna";
            mainViewModel.To = "Tulln";
            mainViewModel.Transport = string.Empty;

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourNothingMissing()
        {
            AddTourViewModel mainViewModel = new AddTourViewModel();
            mainViewModel.Name = "a tour";
            mainViewModel.Description = "something";
            mainViewModel.From = "Vienna";
            mainViewModel.To = "Tulln";
            mainViewModel.Transport = "driving-car";

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(true));

        }
        [Test]
        public void CannotExecuteAddTourLogNothingMissing()
        {
            AddTourLogViewModel mainViewModel = new AddTourLogViewModel(new System.Collections.ObjectModel.ObservableCollection<Project.Models.TourLog>
            {
                new ()
            }, 0);
            mainViewModel.DateTime = "12.12.2025";
            mainViewModel.Comment = "something";
            mainViewModel.TotalTime = 12;

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(true));

        }
        [Test]
        public void CannotExecuteAddTourLogDatetimeMissing()
        {
            AddTourLogViewModel mainViewModel = new AddTourLogViewModel(new System.Collections.ObjectModel.ObservableCollection<Project.Models.TourLog>
            {
                new ()
            }, 0);
            mainViewModel.DateTime = string.Empty;
            mainViewModel.Comment = "something";
            mainViewModel.TotalTime = 12;

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourLogCommentMissing()
        {
            AddTourLogViewModel mainViewModel = new AddTourLogViewModel(new System.Collections.ObjectModel.ObservableCollection<Project.Models.TourLog>
            {
                new ()
            }, 0);
            mainViewModel.DateTime = "12.12.2025";
            mainViewModel.Comment = string.Empty;
            mainViewModel.TotalTime = 12;

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
        [Test]
        public void CannotExecuteAddTourLogTotaltimeMissing()
        {
            AddTourLogViewModel mainViewModel = new AddTourLogViewModel(new System.Collections.ObjectModel.ObservableCollection<Project.Models.TourLog>
            {
                new ()
            }, 0);
            mainViewModel.DateTime = "12.12.2025";
            mainViewModel.Comment = "something";
            mainViewModel.TotalTime = 0;

            bool canExecute = mainViewModel.AddCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
    }
}