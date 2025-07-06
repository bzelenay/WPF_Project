using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Project.Models;
using iText.Bouncycastleconnector;
using System.Diagnostics;

namespace TourPlanner.BusinessLayer
{
    public static class ReportGenerating
    {
        public static void GenerateReportAll(List<Tour> tours)
        {
            const string TARGET_PDF = "all_target.pdf";
            PdfWriter writer = new(TARGET_PDF);
            PdfDocument pdf = new(writer);
            Document document = new(pdf);

            // Create a PdfFont
            var font = PdfFontFactory.CreateFont(StandardFonts.COURIER_BOLD);
            // Add a Paragraph
            document.Add(new Paragraph("Tour Data for all Tours").SetFont(font)).SetFontSize(18);
            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);
            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);
            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);
            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);

            Table table = new Table(UnitValue.CreatePercentArray(7)).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("Name")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Description")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("From")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("To")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Transport Type")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Distance")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Estimated Time")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.SetFontSize(14).SetBackgroundColor(ColorConstants.WHITE);

            foreach (Tour tour in tours)
            {
                table.AddCell(tour.Name);
                table.AddCell(tour.Description);
                table.AddCell(tour.From);
                table.AddCell(tour.To);
                table.AddCell(tour.TransportType);
                table.AddCell(tour.Distance.ToString());
                table.AddCell(tour.EstimatedTime.ToString());
            }
            document.Add(table);
            document.Close();

            using Process fileopener = new();
            fileopener.StartInfo.FileName = "explorer";
            fileopener.StartInfo.Arguments = $"\"{TARGET_PDF}\"";
            fileopener.Start();


        }

        public static void GenerateReportOne(Tour tour, List<TourLog> logs)
        {
            const string TARGET_PDF = "one_target.pdf";
            PdfWriter writer = new(TARGET_PDF);
            PdfDocument pdf = new(writer);
            Document document = new(pdf);

            // Create a PdfFont
            var font = PdfFontFactory.CreateFont(StandardFonts.COURIER_BOLD);
            // Add a Paragraph
            document.Add(new Paragraph("Tour Data for selected Tour:").SetFont(font)).SetFontSize(18);

            List list = new List()
            .SetSymbolIndent(12)
            .SetListSymbol("\u2022")
            .SetFont(font).SetFontSize(12);
            list.Add(new ListItem($"Name: {tour.Name}"))
                    .Add(new ListItem($"Description: {tour.Description}"))
                    .Add(new ListItem($"From: {tour.From}"))
                    .Add(new ListItem($"To: {tour.To}"))
                    .Add(new ListItem($"Transport Type: {tour.TransportType}"))
                    .Add(new ListItem($"Distance: {tour.Distance}"))
                    .Add(new ListItem($"Estimated Time: {tour.EstimatedTime}"));
            document.Add(list);

            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);
            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);
            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);
            document.Add(new Paragraph(" ").SetFont(font)).SetFontSize(18);

            Table table = new Table(UnitValue.CreatePercentArray(6)).UseAllAvailableWidth();
            table.AddHeaderCell(new Cell().Add(new Paragraph("DateTime")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Comment")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Total Time")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Distance")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Rating")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.AddHeaderCell(new Cell().Add(new Paragraph("Difficulty")).SetBackgroundColor(ColorConstants.LIGHT_GRAY));
            table.SetFontSize(14).SetBackgroundColor(ColorConstants.WHITE);

            foreach (TourLog l in logs)
            {
                table.AddCell(l.DateTime);
                table.AddCell(l.Comment);
                table.AddCell(l.TotalTime.ToString());
                table.AddCell(l.TotalDistance.ToString());
                table.AddCell(l.Rating.ToString());
                table.AddCell(l.Difficulty.ToString());
            }
            document.Add(table);
            document.Close();

            using Process fileopener = new();
            fileopener.StartInfo.FileName = "explorer";
            fileopener.StartInfo.Arguments = $"\"{TARGET_PDF}\"";
            fileopener.Start();
        }
    }
}
