using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Project.Models;

namespace TourPlanner.Db
{
    public class Repository
    {
        private readonly Config _configuration;
        private TourDbContext context;
        public Repository(Config configuration)
        {
            _configuration = configuration;
            context = new TourDbContext(_configuration);

            try
            {
                context.Database.EnsureCreated();
            }
            catch (NpgsqlException e)
            {
                Console.WriteLine("Could not connect to database");
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine("Could not update/insert/remove a database entry");
            }
        }

        public void AddTour(Tour tour)
        {
            foreach (TourLog lo in tour.Logs)
            {
                lo.TourId = tour.Id;
                context.Add(tour);
                context.SaveChanges();
            }
            if (tour.Logs.Count == 0)
            {
                context.Add(tour);
                context.SaveChanges();
            }
        }
        public void AddTourLog(TourLog tourlog, int id)
        {
            tourlog.TourId = id;
            context.Add(tourlog);
            context.SaveChanges();
        }

        public List<Tour> GetAllTours()
        {
            return context.Tours.ToList();
        }
        public List<TourLog> GetAllTourLogs(int Id)
        {
            return context.Tourlogs.Where(p => p.TourId == Id).ToList();
        }
        public void RemoveTour(Tour tour)
        {
            var f = context.Tours.Find(tour.Id);
            if (f != null)
            {
                context.Tours.Remove(f);
                context.SaveChanges();
            }
        }
        public void RemoveAllTourLogs(Tour tour)
        {
            var f = GetAllTourLogs(tour.Id);
            if (f != null)
            {
                foreach (TourLog log in f)
                {
                    context.Tourlogs.Remove(log);
                }

                context.SaveChanges();
            }
        }

        public void UpdateTour(Tour tour)
        {
            var f = context.Tours.Single(p => p.Id == tour.Id);
            f.Name = tour.Name;
            f.Description = tour.Description;
            f.From = tour.From;
            f.To = tour.To;
            f.TransportType = tour.TransportType;
            f.Distance = tour.Distance;
            f.EstimatedTime = tour.EstimatedTime;
            f.DirectionsJson = tour.DirectionsJson;
            context.SaveChanges();
        }

        public void UpdateTourLog(TourLog tourlog, int id)
        {
            var f = GetAllTourLogs(id);
            var l = f.Single(m => m.Id == tourlog.Id);
            l.DateTime = tourlog.DateTime;
            l.Comment = tourlog.Comment;
            l.Difficulty = tourlog.Difficulty;
            l.Distance = tourlog.Distance;
            l.TotalTime = tourlog.TotalTime;
            l.Rating = tourlog.Rating;
            context.SaveChanges();
        }

        public void RemoveTourLog(TourLog lo)
        {
            var f = context.Tourlogs.Find(lo.Id);
            if (f != null)
            {
                context.Tourlogs.Remove(f);
                context.SaveChanges();
            }
        }

        public Tour GetTourById(int id)
        {
            return context.Tours
                .Include(t => t.Logs)
                .FirstOrDefault(t => t.Id == id);
        }
    }
}
