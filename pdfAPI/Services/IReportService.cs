using pdfAPI.Models;

namespace pdfAPI.Services
{
    public interface IReportService
    {
        byte[] GenerateLabReport(
            PatientReportModel model);
    }
}