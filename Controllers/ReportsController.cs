using ClosedXML.Excel;
using LabReportApp.Data;
using LabReportApp.Models;
using LabReportApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xceed.Words.NET;
using Xceed.Document.NET;

namespace LabReportApp.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reports - Raporları Listele
        public async Task<IActionResult> Index()
        {
            var reports = await _context.LabReports
                .OrderByDescending(x => x.Date)
                .ToListAsync();
            
            // İstatistikler
            var exportableReports = reports.Count(x => x.IsExportable);
            var nonExportableReports = reports.Count - exportableReports;
            
            ViewBag.TotalReports = reports.Count;
            ViewBag.ExportableReports = exportableReports;
            ViewBag.NonExportableReports = nonExportableReports;
            
            // Varsayılan export seçeneklerini view'a gönder
            ViewBag.ExportOptions = new ReportExportOptions();
            
            return View(reports);
        }

        // GET: Reports/Create - Yeni Rapor Oluştur
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Reports/Create - Raporu Kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LabReport model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Date = DateTime.Now; // Şu anki tarih
            _context.LabReports.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Rapor başarıyla oluşturuldu!";
            return RedirectToAction("Index");
        }

        // 🔴 EXCEL'E AKTARMA FONKSİYONU (SEÇİLİ KOLONLARLA)
        [HttpPost]
        public async Task<IActionResult> ExportToExcel(ReportExportOptions options)
        {
            // 1) Veritabanından tüm raporları al
            var reports = await _context.LabReports.OrderByDescending(x => x.Date).ToListAsync();

            // 2) Excel dosyasını oluştur
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Laboratuvar Raporları");

                int col = 1;

                // 3) Başlık satırı: Kullanıcının seçtiği kolonlara göre
                if (options.IncludeId)
                {
                    worksheet.Cell(1, col).Value = "ID";
                    col++;
                }
                if (options.IncludeStudentName)
                {
                    worksheet.Cell(1, col).Value = "Öğrenci Adı";
                    col++;
                }
                if (options.IncludeExperimentName)
                {
                    worksheet.Cell(1, col).Value = "Deney Adı";
                    col++;
                }
                if (options.IncludeDate)
                {
                    worksheet.Cell(1, col).Value = "Tarih";
                    col++;
                }
                if (options.IncludeGrade)
                {
                    worksheet.Cell(1, col).Value = "Not";
                    col++;
                }
                if (options.IncludeContent)
                {
                    worksheet.Cell(1, col).Value = "Rapor Metni";
                    col++;
                }

                int totalColumns = col - 1;

                // Başlık satırını stillendir
                if (totalColumns > 0)
                {
                    var headerRange = worksheet.Range(1, 1, 1, totalColumns);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                // 4) Veri satırları
                int row = 2;
                foreach (var r in reports)
                {
                    col = 1; // Her satırda baştan başla

                    if (options.IncludeId)
                    {
                        worksheet.Cell(row, col).Value = r.Id;
                        col++;
                    }
                    if (options.IncludeStudentName)
                    {
                        worksheet.Cell(row, col).Value = r.StudentName;
                        col++;
                    }
                    if (options.IncludeExperimentName)
                    {
                        worksheet.Cell(row, col).Value = r.ExperimentName;
                        col++;
                    }
                    if (options.IncludeDate)
                    {
                        worksheet.Cell(row, col).Value = r.Date.ToString("dd.MM.yyyy");
                        col++;
                    }
                    if (options.IncludeGrade)
                    {
                        worksheet.Cell(row, col).Value = r.Grade;
                        col++;
                    }
                    if (options.IncludeContent)
                    {
                        worksheet.Cell(row, col).Value = r.Content;
                        col++;
                    }

                    row++;
                }

                // 5) Otomatik kolon genişliği
                worksheet.Columns().AdjustToContents();

                // 6) Kenarlıklar
                if (totalColumns > 0 && row > 1)
                {
                    var dataRange = worksheet.Range(1, 1, row - 1, totalColumns);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                }

                // 7) Dosyayı MemoryStream'e kaydet
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    // 8) Kullanıcıya dosya indirt
                    string fileName = $"LaboratuvarRaporlari_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName
                    );
                }
            }
        }

        // 📊 TEK RAPORU EXCEL'E AKTAR
        public async Task<IActionResult> ExportSingleToExcel(int id)
        {
            var report = await _context.LabReports.FindAsync(id);
            
            if (report == null)
            {
                return NotFound();
            }

            if (!report.IsExportable)
            {
                TempData["ErrorMessage"] = "Bu rapor Excel'e aktarılamaz.";
                return RedirectToAction("Index");
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Rapor Detayı");

                // Başlık
                worksheet.Cell(1, 1).Value = "LABORATUVAR RAPORU";
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                worksheet.Range(1, 1, 1, 2).Merge();

                // Boş satır
                int row = 3;

                // Rapor Bilgileri
                worksheet.Cell(row, 1).Value = "Rapor No:";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                worksheet.Cell(row, 2).Value = report.Id;
                row++;

                worksheet.Cell(row, 1).Value = "Öğrenci Adı:";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                worksheet.Cell(row, 2).Value = report.StudentName;
                row++;

                worksheet.Cell(row, 1).Value = "Deney Adı:";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                worksheet.Cell(row, 2).Value = report.ExperimentName;
                row++;

                worksheet.Cell(row, 1).Value = "Tarih:";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                worksheet.Cell(row, 2).Value = report.Date.ToString("dd.MM.yyyy");
                row++;

                worksheet.Cell(row, 1).Value = "Not:";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                worksheet.Cell(row, 2).Value = report.Grade;
                row += 2;

                // Rapor Metni
                worksheet.Cell(row, 1).Value = "Rapor Metni:";
                worksheet.Cell(row, 1).Style.Font.Bold = true;
                row++;

                worksheet.Cell(row, 1).Value = report.Content;
                worksheet.Cell(row, 1).Style.Alignment.WrapText = true;
                worksheet.Range(row, 1, row, 2).Merge();
                
                // Stil
                worksheet.Column(1).Width = 20;
                worksheet.Column(2).Width = 60;

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    string fileName = $"{report.StudentName}_{report.ExperimentName}_{DateTime.Now:yyyyMMdd}.xlsx";

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName
                    );
                }
            }
        }

        // 📄 TEK RAPORU WORD'E AKTAR (Pages ile açılabilir)
        public async Task<IActionResult> ExportSingleToWord(int id)
        {
            var report = await _context.LabReports.FindAsync(id);
            
            if (report == null)
            {
                return NotFound();
            }

            if (!report.IsExportable)
            {
                TempData["ErrorMessage"] = "Bu rapor Word'e aktarılamaz.";
                return RedirectToAction("Index");
            }

            using (var stream = new MemoryStream())
            {
                using (var doc = DocX.Create(stream))
                {
                    // Başlık
                    var title = doc.InsertParagraph("LABORATUVAR RAPORU")
                        .FontSize(18)
                        .Bold()
                        .Alignment = Alignment.center;

                    doc.InsertParagraph(); // Boş satır

                    // Rapor Bilgileri
                    doc.InsertParagraph($"Rapor No: {report.Id}").Bold();
                    doc.InsertParagraph($"Öğrenci Adı: {report.StudentName}").FontSize(12);
                    doc.InsertParagraph($"Deney Adı: {report.ExperimentName}").FontSize(12);
                    doc.InsertParagraph($"Tarih: {report.Date:dd.MM.yyyy}").FontSize(12);
                    doc.InsertParagraph($"Not: {report.Grade}").FontSize(12);

                    doc.InsertParagraph(); // Boş satır
                    doc.InsertParagraph(); // Boş satır

                    // Rapor Metni
                    doc.InsertParagraph("Rapor Metni:").Bold().FontSize(14);
                    doc.InsertParagraph(report.Content).FontSize(11);

                    doc.Save();
                }

                var content = stream.ToArray();
                string fileName = $"{report.StudentName}_{report.ExperimentName}_{DateTime.Now:yyyyMMdd}.docx";

                return File(
                    content,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    fileName
                );
            }
        }

        // 📄 WORD BELGESİNE AKTARMA FONKSİYONU (Toplu - Pages ile açılabilir)
        public async Task<IActionResult> ExportToWord()
        {
            // 1) Veritabanından tüm raporları al
            var reports = await _context.LabReports.ToListAsync();

            // 2) Word belgesini oluştur
            using (var stream = new MemoryStream())
            {
                using (var doc = DocX.Create(stream))
                {
                    // Başlık ekle
                    var title = doc.InsertParagraph("LABORATUVAR RAPORLARI")
                        .FontSize(18)
                        .Bold()
                        .Alignment = Alignment.center;

                    doc.InsertParagraph(); // Boş satır

                    // Tarih bilgisi
                    doc.InsertParagraph($"Rapor Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}")
                        .FontSize(10)
                        .Italic();

                    doc.InsertParagraph(); // Boş satır

                    // Tablo oluştur (5 kolon: ID, Öğrenci Adı, Deney Adı, Tarih, Not)
                    var table = doc.AddTable(reports.Count + 1, 5);
                    table.Design = TableDesign.LightGridAccent1;
                    
                    // Başlık satırı
                    table.Rows[0].Cells[0].Paragraphs[0].Append("ID").Bold();
                    table.Rows[0].Cells[1].Paragraphs[0].Append("Öğrenci Adı").Bold();
                    table.Rows[0].Cells[2].Paragraphs[0].Append("Deney Adı").Bold();
                    table.Rows[0].Cells[3].Paragraphs[0].Append("Tarih").Bold();
                    table.Rows[0].Cells[4].Paragraphs[0].Append("Not").Bold();

                    // Başlık satırını ortala
                    foreach (var cell in table.Rows[0].Cells)
                    {
                        cell.Paragraphs[0].Alignment = Alignment.center;
                    }

                    // Verileri ekle
                    int rowIndex = 1;
                    foreach (var report in reports)
                    {
                        table.Rows[rowIndex].Cells[0].Paragraphs[0].Append(report.Id.ToString());
                        table.Rows[rowIndex].Cells[1].Paragraphs[0].Append(report.StudentName);
                        table.Rows[rowIndex].Cells[2].Paragraphs[0].Append(report.ExperimentName);
                        table.Rows[rowIndex].Cells[3].Paragraphs[0].Append(report.Date.ToString("dd.MM.yyyy"));
                        table.Rows[rowIndex].Cells[4].Paragraphs[0].Append(report.Grade);
                        
                        // ID ve Tarih kolonlarını ortala
                        table.Rows[rowIndex].Cells[0].Paragraphs[0].Alignment = Alignment.center;
                        table.Rows[rowIndex].Cells[3].Paragraphs[0].Alignment = Alignment.center;
                        table.Rows[rowIndex].Cells[4].Paragraphs[0].Alignment = Alignment.center;
                        
                        rowIndex++;
                    }

                    // Tabloyu belgeye ekle
                    doc.InsertTable(table);

                    doc.InsertParagraph(); // Boş satır

                    // Özet bilgi
                    doc.InsertParagraph($"Toplam Rapor Sayısı: {reports.Count}")
                        .FontSize(10)
                        .Bold();

                    // Belgeyi kaydet
                    doc.Save();
                }

                var content = stream.ToArray();

                // 3) Kullanıcıya dosya indirt
                string fileName = $"LaboratuvarRaporlari_{DateTime.Now:yyyyMMddHHmmss}.docx";

                return File(
                    content,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    fileName
                );
            }
        }
    }
}
