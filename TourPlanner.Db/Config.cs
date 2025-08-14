using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace TourPlanner.Db
{
    public class Config
    {
        public Config()
        {
            IConfiguration config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.Parent.FullName)
            .AddJsonFile(".\\TourPlanner.Db\\configuration.json")
            .Build();

            BaseConnectionString = config["BaseConnectionString"];
            Username = config["Username"];
            Password = config["Password"];
        }

        public string? BaseConnectionString = string.Empty;
        public string? Username = string.Empty;
        public string? Password = string.Empty;
    }
}
