using System.Configuration;
using System.Data;
using System.Windows;
using log4net;
using log4net.Config;
using System.IO;
using System.Reflection;
using TourPlanner.Db;


namespace Project
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Config configuration = new Config();
        public static Repository repo = new Repository(configuration);
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var logRepo = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepo, new FileInfo("log4net.config"));

            var mapFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MapAssets");
            Project.Helpers.MinimalWebServer.Start(mapFolder, 9696);

        }

    }


}
