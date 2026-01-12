namespace LabReportApp.ViewModels
{
    public class ReportExportOptions
    {
        public bool IncludeId { get; set; } = true;
        public bool IncludeStudentName { get; set; } = true;
        public bool IncludeExperimentName { get; set; } = true;
        public bool IncludeDate { get; set; } = true;
        public bool IncludeGrade { get; set; } = true;
        public bool IncludeContent { get; set; } = true;
    }
}
