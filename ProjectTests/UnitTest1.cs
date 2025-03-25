using Project.ViewModel;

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
            MainViewModel mainViewModel = new();
            mainViewModel.SelectedTour = null;

            bool canExecute = mainViewModel.ModifyTourCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }

        [Test]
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

        }

        [Test]
        public void CannotExecuteDeleteButton()
        {
            MainViewModel mainViewModel = new();
            mainViewModel.SelectedTour = null;

            bool canExecute = mainViewModel.DeleteTourCommand.CanExecute(null);

            Assert.That(canExecute, Is.EqualTo(false));

        }
    }
}