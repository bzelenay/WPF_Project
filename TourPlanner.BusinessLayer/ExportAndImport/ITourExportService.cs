using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TourPlanner.Db;
using Project.Models;

namespace TourPlanner.BusinessLayer.ExportAndImport
{
    public interface ITourExportService
    {
        string GetTourJson(int tourId);
    }
}
