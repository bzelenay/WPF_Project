using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Models;

namespace TourPlanner.Db
{
    class TourDbContext : DbContext
    {
        private readonly string _connectionString;

        public DbSet<Tour> Tours { get; set; }
        public DbSet<TourLog> Tourlogs { get; set; }

        public TourDbContext(Config configuration)
        {
            var builder = new NpgsqlConnectionStringBuilder(configuration.BaseConnectionString)
            {
                Username = configuration.Username,
                Password = configuration.Password
            };
            _connectionString = builder.ConnectionString;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(_connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tour>().HasKey(f => f.Id);
            modelBuilder.Entity<TourLog>().HasKey(f => f.Id);
        }
    }
}