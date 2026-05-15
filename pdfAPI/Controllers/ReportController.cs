using pdfAPI.Models;
using pdfAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace pdfAPI.Controllers
{
    [ApiController]
    [Route("api/report")]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(
            IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet]
        public IActionResult GenerateReport()
        {
            var model = new PatientReportModel
            {
                PatientName = "SOFTEAZY",
                Age = "24Y",
                Gender = "Male",
                ReferredBy = "SELF",
                ReportNo = "RID20250681",
                CollectionDate = "09-02-2025 08:43 PM",
                ReportDate = "09-02-2025 09:53 PM",
                ProfileName = "LEVER PROFILE",

                Tests = new List<TestItem>
                {
                    new TestItem
                    {
                        Investigation = "S. Bilirubin (Total)",
                        Method = "Diazo Method",
                        Result = "1",
                        ReferenceRange = "0 - 1.2",
                        Unit = "mg/dl",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "S. Bilirubin (Direct)",
                        Method = "Diazo Method",
                        Result = "0.3",
                        ReferenceRange = "0 - 0.4",
                        Unit = "mg/dl",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "S. Bilirubin (Indirect)",
                        Method = "Calculated",
                        Result = "0.70",
                        ReferenceRange = "0 - 0.8",
                        Unit = "mg/dl",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "Total Protein",
                        Method = "Biuret Method",
                        Result = "9.1",
                        ReferenceRange = "6 - 7.8",
                        Unit = "g/dl",
                        Status = "High"
                    },
                    new TestItem
                    {
                        Investigation = "Albumin",
                        Method = "BCG Method",
                        Result = "4.2",
                        ReferenceRange = "3.2 - 4.5",
                        Unit = "g/dl",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "Globulin",
                        Method = "Calculated",
                        Result = "2.80",
                        ReferenceRange = "2.3 - 3.5",
                        Unit = "g/dl",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "A/G Ratio",
                        Method = "Calculated",
                        Result = "1.50",
                        ReferenceRange = "1 - 2.3",
                        Unit = "ratio",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "SGPT (ALT)",
                        Method = "IFCC Without P-5-P",
                        Result = "40",
                        ReferenceRange = "7 - 56",
                        Unit = "IU/L",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "SGOT (AST)",
                        Method = "IFCC Without P-5-P",
                        Result = "89",
                        ReferenceRange = "5 - 40",
                        Unit = "IU/L",
                        Status = "High"
                    },
                    new TestItem
                    {
                        Investigation = "Alkaline Phosphatase",
                        Method = "PNPP Kinetic",
                        Result = "132",
                        ReferenceRange = "25 - 147",
                        Unit = "IU/L",
                        Status = "Normal"
                    },
                    new TestItem
                    {
                        Investigation = "Gamma G.T.",
                        Method = "GPO-PAP Kinetic",
                        Result = "76",
                        ReferenceRange = "30 - 50",
                        Unit = "U/L",
                        Status = "High"
                    }
                },
                Interpretations = new List<InterpretationItem>
                {
                    new InterpretationItem
                    {
                        Title = "Total Protein",
                        Description = "Increased total protein levels may point to chronic inflammation, infections, or hematologic conditions such as multiple myeloma, requiring clinical assessment."
                    },
                    new InterpretationItem
                    {
                        Title = "SGOT (AST)",
                        Description = "High SGOT may suggest liver or cardiac pathology, or muscle damage. Clinical correlation and additional diagnostic testing are recommended.",
                        IsUrgent = true
                    },
                    new InterpretationItem
                    {
                        Title = "Gamma G.T.",
                        Description = "Elevated Gamma G.T. levels may suggest liver disease, bile duct obstruction, or alcohol-induced liver injury. Immediate medical evaluation is advised.",
                        IsUrgent = true
                    }
                }
            };

            byte[] pdf =
                _reportService.GenerateLabReport(model);

            return File(
                pdf,
                "application/pdf",
                "LabReport.pdf");
        }
    }
}
