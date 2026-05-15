using pdfAPI.Models;
using pdfAPI.Reports;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace pdfAPI.Services
{
    public class ReportService : IReportService
    {
        public byte[] GenerateLabReport(
            PatientReportModel model)
        {
            QuestPDF.Settings.License =
                LicenseType.Community;

            var document =
                new LabReportDocument(model);

            return document.GeneratePdf();
        }
    }
}
