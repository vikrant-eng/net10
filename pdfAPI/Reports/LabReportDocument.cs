using pdfAPI.Models;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace pdfAPI.Reports
{
    public class LabReportDocument : IDocument
    {
        private const string Navy = "#18284D";
        private const string Red = "#EA3333";
        private const string Blue = "#1688C8";
        private const string Orange = "#F05A28";
        private const string Green = "#099B4C";
        private const string LightBorder = "#C8C8C8";

        private readonly PatientReportModel _model;

        public LabReportDocument(PatientReportModel model)
        {
            _model = model;
        }

        public DocumentMetadata GetMetadata()
            => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(22);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Lato"));

                page.Header().Element(ComposeHeader);

                page.Content().Layers(layers =>
                {
                    layers.Layer()
                        .AlignCenter()
                        .TranslateY(180)
                        .Width(250)
                        .Height(250)
                        .Svg(WatermarkSvg());

                    layers.PrimaryLayer().Element(ComposeBody);
                });

                page.Footer().Element(ComposeFooter);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().Height(96).Layers(layers =>
                {
                    layers.Layer()
                        .AlignRight()
                        .Width(92)
                        .Height(86)
                        .Svg(HeaderCurveSvg());

                    layers.PrimaryLayer().PaddingTop(6).Row(row =>
                    {
                        row.ConstantItem(88)
                            .PaddingTop(15)
                            .Column(c =>
                            {
                                c.Item()
                                    .AlignCenter()
                                    .Width(58)
                                    .Height(58)
                                    .Svg(LogoSvg(1));

                                c.Item()
                                    .AlignCenter()
                                    .Text("SOFTEAZY PATHOPRO")
                                    .FontSize(4.5f)
                                    .Bold();
                            });

                        row.RelativeItem().PaddingLeft(12).Column(c =>
                        {
                            c.Item()
                                .Text("SOFTEAZY PATHOPRO")
                                .FontSize(27)
                                .Bold()
                                .FontColor(Navy);

                            c.Item()
                                .Text("SMART & USER-FRIENDLY PATHOLOGY SOFTWARE")
                                .FontSize(11.5f)
                                .SemiBold()
                                .FontColor(Navy);

                            c.Item().PaddingTop(3).Row(info =>
                            {
                                info.RelativeItem().Column(left =>
                                {
                                    left.Item()
                                        .Text("DR.SOFTEAZY")
                                        .FontSize(12.5f)
                                        .Bold()
                                        .FontColor(Red);

                                    left.Item().Text("M.B.B.S MD, NEW-DELHI").FontSize(8.5f).SemiBold();
                                    left.Item().Text("Reg. No. 12345").FontSize(8);
                                });

                                info.ConstantItem(145).Column(right =>
                                {
                                    right.Item()
                                        .Text("PATHOPRO")
                                        .FontSize(12.5f)
                                        .Bold()
                                        .FontColor(Red);

                                    right.Item().Text("B.M.L.T").FontSize(8.5f).SemiBold();
                                    right.Item().Text("DELHI UNIVERSITY").FontSize(8);
                                });
                            });
                        });
                    });
                });

                col.Item().LineHorizontal(1.2f).LineColor(Colors.Black);

                col.Item()
                    .Height(13)
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(8.5f).SemiBold().FontColor(Navy));
                        text.Span("ADDRESS : 123 COLONY UNKNOWN STREET NEW DELHI,110001  |  ");
                        text.Span("  +916200844974  ").FontColor(Navy);
                        text.Span("|  support@softeazy.in");
                    });
            });
        }

        private void ComposeBody(IContainer container)
        {
            container.PaddingTop(3).Column(col =>
            {
                col.Item().Element(ComposePatientDetails);

                col.Item()
                    .PaddingTop(8)
                    .AlignCenter()
                    .Text(_model.ProfileName)
                    .FontSize(16)
                    .Bold()
                    .FontColor("#333333");

                col.Item()
                    .PaddingTop(12)
                    .PaddingHorizontal(70)
                    .Element(ComposeTestsTable);

                col.Item()
                    .PaddingTop(7)
                    .Element(ComposeInterpretation);

                col.Item()
                    .PaddingTop(4)
                    .AlignCenter()
                    .Width(118)
                    .Column(c =>
                    {
                        c.Item().Height(19).Svg(BarcodeSvg(_model.ReportNo));
                        c.Item().AlignCenter().Text(_model.ReportNo).FontSize(7);
                    });

                col.Item()
                    .PaddingTop(2)
                    .Element(ComposeSignatures);
            });
        }

        private void ComposePatientDetails(IContainer container)
        {
            container
                .Border(1)
                .BorderColor(LightBorder)
                .CornerRadius(3)
                .Padding(10)
                .Row(row =>
                {
                    row.RelativeItem(2).Column(c =>
                    {
                        ComposeDetailRow(c, "Patient Name :", _model.PatientName);
                        ComposeDetailRow(c, "Age/Sex :", _model.AgeSex);
                        ComposeDetailRow(c, "Referred By :", _model.ReferredBy);
                    });

                    row.RelativeItem(2).Column(c =>
                    {
                        ComposeDetailRow(c, "Report ID :", _model.ReportNo);
                        ComposeDetailRow(c, "Collection Date :", _model.CollectionDate);
                        ComposeDetailRow(c, "Report Date :", _model.ReportDate);
                    });

                    row.ConstantItem(86)
                        .AlignRight()
                        .Height(76)
                        .Width(76)
                        .Image(GenerateQrCode());
                });
        }

        private static void ComposeDetailRow(ColumnDescriptor column, string label, string value)
        {
            column.Item().PaddingBottom(11).Row(row =>
            {
                row.ConstantItem(105).Text(label).Bold().FontSize(10.5f);
                row.RelativeItem().Text(value).FontSize(10.5f);
            });
        }

        private void ComposeTestsTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3.1f);
                    columns.RelativeColumn(1.05f);
                    columns.RelativeColumn(1.6f);
                    columns.RelativeColumn(1.1f);
                });

                table.Header(header =>
                {
                    HeaderCell(header.Cell(), "Investigation");
                    HeaderCell(header.Cell(), "Result");
                    HeaderCell(header.Cell(), "Ref. Range");
                    HeaderCell(header.Cell(), "Unit");
                });

                foreach (var item in _model.Tests)
                {
                    table.Cell().PaddingBottom(5).Column(c =>
                    {
                        c.Item().Text(item.DisplayName).FontSize(8.4f);

                        if (!string.IsNullOrWhiteSpace(item.Method))
                        {
                            c.Item()
                                .Text($"Method: {item.Method}")
                                .FontSize(6.1f)
                                .Italic();
                        }
                    });

                    table.Cell()
                        .PaddingBottom(5)
                        .Text(text =>
                        {
                            var span = text.Span(item.Result).FontSize(8.4f);

                            if (item.IsAbnormal)
                            {
                                span.Bold();
                            }
                        });

                    table.Cell()
                        .PaddingBottom(5)
                        .Text(item.DisplayRange)
                        .FontSize(8.4f);

                    table.Cell()
                        .PaddingBottom(5)
                        .Text(item.Unit)
                        .FontSize(8.4f);
                }
            });
        }

        private static void HeaderCell(IContainer container, string text)
        {
            container
                .PaddingBottom(6)
                .Text(text)
                .Bold()
                .FontSize(8.2f);
        }

        private void ComposeInterpretation(IContainer container)
        {
            container
                .Border(0.7f)
                .BorderColor(Colors.Black)
                .CornerRadius(2)
                .PaddingHorizontal(14)
                .PaddingVertical(7)
                .Column(col =>
                {
                    col.Item().LineHorizontal(0.8f).LineColor(Colors.Black);
                    col.Item().PaddingTop(4).Text("Interpretation:").Bold().FontSize(9.3f);

                    foreach (var item in _model.Interpretations)
                    {
                        col.Item().PaddingTop(4).Text(text =>
                        {
                            text.DefaultTextStyle(x => x.FontSize(8.3f).LineHeight(1.08f));
                            text.Span("-  ").SemiBold();
                            text.Span($"{item.Title} : ").Bold();
                            text.Span(item.Description);

                            if (item.IsUrgent)
                            {
                                text.Span(" Urgent checkup advised: Extremely high result!").Bold();
                            }
                        });
                    }

                    col.Item().PaddingTop(6).LineHorizontal(0.8f).LineColor(Colors.Black);
                });
        }

        private void ComposeSignatures(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item()
                        .Border(0.7f)
                        .BorderColor(Colors.Black)
                        .Padding(8)
                        .Width(220)
                        .Column(box =>
                        {
                            box.Item().AlignCenter().Width(70).Height(25).Svg(SignatureSvg());
                            box.Item().AlignCenter().Text("SoftEazy PathoPro,").FontSize(11);
                            box.Item().AlignCenter().PaddingTop(4).Text("B.M.L.T. Pathology, India").FontSize(11);
                        });
                });

                row.RelativeItem().AlignRight().PaddingTop(44).Width(140).Column(c =>
                {
                    c.Item().AlignCenter().Width(62).Height(24).Svg(SignatureSvg());
                    c.Item().AlignCenter().Text("PathoPro").Bold().FontSize(9);
                    c.Item().AlignCenter().Text("Lab Technician").SemiBold().FontSize(7.5f);
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem()
                        .AlignCenter()
                        .Text("* Lab is not responsible for patient's identification")
                        .FontSize(8.2f);

                    row.RelativeItem()
                        .AlignCenter()
                        .Text("* This report is not valid for medical legal purpose")
                        .FontSize(8.2f);
                });

                col.Item().PaddingTop(2).LineHorizontal(1.2f).LineColor(Colors.Black);

                col.Item()
                    .PaddingTop(2)
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(5.7f).FontColor("#777777"));
                        text.Span("Note : ").Bold().FontColor(Colors.Black);
                        text.Span("Test results are thoroughly checked; however, in case of unexpected findings due to machine or typographical errors, please contact the lab immediately for a free re-evaluation. Clinical correlation is advised.");
                    });
            });
        }

        private byte[] GenerateQrCode()
        {
            using var qrGenerator = new QRCodeGenerator();

            using QRCodeData qrCodeData = qrGenerator.CreateQrCode(
                $"https://yourdomain.com/verify/{_model.ReportNo}",
                QRCodeGenerator.ECCLevel.Q);

            var qrCode = new PngByteQRCode(qrCodeData);

            return qrCode.GetGraphic(10);
        }

        private static string LogoSvg(float opacity)
        {
            return $"""
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 120 120">
                  <g opacity="{opacity}">
                    <path d="M104 25C66 18 35 31 21 59c-9 18-3 37 14 48C8 98-2 69 12 43 26 18 61 9 104 25Z" fill="{Blue}"/>
                    <path d="M100 24c-34 1-58 13-72 35 20-16 43-20 72-35Z" fill="#9B1D7A"/>
                    <path d="M24 88c30 21 64 15 80-12 7-12 6-27-1-39 23 25 16 63-16 78-23 11-47 4-63-27Z" fill="{Orange}"/>
                    <path d="M41 88c12 8 35 8 48-5" fill="none" stroke="#2D9DD3" stroke-width="7" stroke-linecap="round"/>
                    <path d="M58 33h17L65 53h14L51 88l8-27H45z" fill="{Navy}"/>
                    <path d="M51 73h29" stroke="{Orange}" stroke-width="5" stroke-linecap="round"/>
                    <path d="M58 84h23" stroke="{Blue}" stroke-width="5" stroke-linecap="round"/>
                    <path d="M67 42l10 5M52 53l10 4" stroke="#E53935" stroke-width="4" stroke-linecap="round"/>
                  </g>
                </svg>
                """;
        }

        private static string BarcodeSvg(string reportNo)
        {
            var payload = string.IsNullOrWhiteSpace(reportNo)
                ? "RID20250681"
                : reportNo;

            var bars = new List<string>();
            var x = 8;

            foreach (var character in payload)
            {
                var pattern = character * 37 + payload.Length;

                for (var bit = 0; bit < 7 && x < 174; bit++)
                {
                    var barWidth = ((pattern >> bit) & 1) == 1 ? 2 : 1;
                    var gap = bit % 3 == 0 ? 2 : 1;
                    bars.Add($"""<rect x="{x}" y="1" width="{barWidth}" height="31" fill="black"/>""");
                    x += barWidth + gap;
                }

                x += 2;
            }

            return $"""
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 190 34" preserveAspectRatio="none">
                  <rect width="190" height="34" fill="white"/>
                  {string.Join(Environment.NewLine, bars)}
                </svg>
                """;
        }

        private static string WatermarkSvg()
        {
            return $"""
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 120 120">
                  <g opacity="0.12">
                    {LogoSvg(1).Replace("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 120 120\">", string.Empty).Replace("</svg>", string.Empty)}
                  </g>
                </svg>
                """;
        }

        private static string HeaderCurveSvg()
        {
            return $"""
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 120 120">
                  <path d="M0 0h120v120H76C84 73 58 31 0 0Z" fill="#E34B30"/>
                  <path d="M0 0c44 18 72 56 84 120h-8C64 62 38 24 0 0Z" fill="white"/>
                  <path d="M0 0c39 18 62 59 68 120h-16C44 68 25 28 0 0Z" fill="#D7B3D3" opacity="0.75"/>
                  <path d="M0 0c31 18 49 58 55 120h-16C32 68 17 30 0 0Z" fill="#EFE7F0"/>
                </svg>
                """;
        }

        private static string SignatureSvg()
        {
            return """
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 120 46">
                  <path d="M9 31c12-26 26-28 22-7-4 22-23 14-11-3 13-19 33-4 19 13 16-20 31-32 24-10-5 18 10 4 20-3 8-5 16-4 28-13" fill="none" stroke="#111" stroke-width="2" stroke-linecap="round"/>
                  <path d="M18 38c31 2 54-1 86-11" fill="none" stroke="#111" stroke-width="1.4" stroke-linecap="round"/>
                  <text x="17" y="19" font-size="8" font-family="serif" font-style="italic">Signature</text>
                </svg>
                """;
        }
    }
}
