using Project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TourPlanner.Db;

namespace TourPlanner.BusinessLayer.ExportAndImport
{
    public class TourExportService : ITourExportService
    {
        private readonly IRepository _tourRepository;

        public TourExportService(IRepository tourRepository)
        {
            _tourRepository = tourRepository;
        }

        public string GetTourJson(int tourId)
        {
            var tour = _tourRepository.GetTourById(tourId);
            if (tour == null)
                throw new Exception("Tour not found");

            // If Tour has logs, include them
            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(tour, options);
        }
    }
}


            