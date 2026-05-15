namespace pdfAPI.Models
{
    public class TestItem
    {
        public string TestName { get; set; } = string.Empty;
        public string Investigation { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Result { get; set; } = string.Empty;
        public string Range { get; set; } = string.Empty;
        public string ReferenceRange { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public string DisplayName =>
            string.IsNullOrWhiteSpace(Investigation)
                ? TestName
                : Investigation;

        public string DisplayRange =>
            string.IsNullOrWhiteSpace(ReferenceRange)
                ? Range
                : ReferenceRange;

        public bool IsAbnormal =>
            Status.Equals("High", StringComparison.OrdinalIgnoreCase)
            || Status.Equals("Low", StringComparison.OrdinalIgnoreCase)
            || Status.Equals("Abnormal", StringComparison.OrdinalIgnoreCase);
    }

    public class InterpretationItem
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsUrgent { get; set; }
    }

    public class PatientReportModel
    {
        public string PatientName { get; set; } = string.Empty;
        public string Age { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string ReferredBy { get; set; } = string.Empty;
        public string ReportNo { get; set; } = string.Empty;
        public string CollectionDate { get; set; } = string.Empty;
        public string ReportDate { get; set; } = string.Empty;
        public string ProfileName { get; set; } = "LEVER PROFILE";

        public string AgeSex =>
            string.IsNullOrWhiteSpace(Gender)
                ? Age
                : $"{Age}/{Gender}";

        public List<TestItem> Tests { get; set; } = new();

        public List<InterpretationItem> Interpretations { get; set; } = new();
    }
}
