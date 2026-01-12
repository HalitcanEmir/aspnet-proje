namespace LabReportApp.Models
{
    public class LabReport
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string ExperimentName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Grade { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty; // Rapor metni (serbest yazı)
        public bool IsExportable { get; set; } = true; // Excel/Word olarak indirilebilir mi?
    }
}
