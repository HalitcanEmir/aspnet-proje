using Microsoft.EntityFrameworkCore;
using LabReportApp.Models;

namespace LabReportApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<LabReport> LabReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Örnek veriler (test için)
            modelBuilder.Entity<LabReport>().HasData(
                new LabReport
                {
                    Id = 1,
                    StudentName = "Ali Yılmaz",
                    ExperimentName = "Asit Baz Titrasyonu",
                    Date = DateTime.Now.AddDays(-10),
                    Grade = "A",
                    Content = "Bu deneyde 0.1 M HCl çözeltisi ile 0.1 M NaOH çözeltisinin titrasyonu gerçekleştirildi. Fenolftalein indikatörü kullanıldı. Denkleştirme noktası hassas bir şekilde belirlendi.",
                    IsExportable = true // İndirilebilir
                },
                new LabReport
                {
                    Id = 2,
                    StudentName = "Ayşe Demir",
                    ExperimentName = "Ohm Kanunu",
                    Date = DateTime.Now.AddDays(-8),
                    Grade = "B",
                    Content = "Farklı dirençler üzerinden geçen akım ve gerilim değerleri ölçüldü. V=I.R bağıntısı doğrulandı. Grafik çizildi ve doğrusal ilişki gözlemlendi.",
                    IsExportable = true // İndirilebilir
                },
                new LabReport
                {
                    Id = 3,
                    StudentName = "Mehmet Kaya",
                    ExperimentName = "Newton'un Hareket Kanunları",
                    Date = DateTime.Now.AddDays(-5),
                    Grade = "A",
                    Content = "Farklı kütleler üzerine uygulanan kuvvet ve oluşan ivme arasındaki ilişki incelendi. F=m.a denklemi deneysel olarak doğrulandı.",
                    IsExportable = false // İndirilemez
                },
                new LabReport
                {
                    Id = 4,
                    StudentName = "Fatma Öztürk",
                    ExperimentName = "Kimyasal Reaksiyonlar",
                    Date = DateTime.Now.AddDays(-3),
                    Grade = "B+",
                    Content = "Çinko metal ile hidroklorik asit arasındaki reaksiyon gözlemlendi. Hidrojen gazı açığa çıktı. Reaksiyon denklemi yazıldı ve dengelendi.",
                    IsExportable = true // İndirilebilir
                },
                new LabReport
                {
                    Id = 5,
                    StudentName = "Ahmet Çelik",
                    ExperimentName = "Elektrik Devreleri",
                    Date = DateTime.Now.AddDays(-1),
                    Grade = "A-",
                    Content = "Seri ve paralel bağlı dirençlerin toplam direnci hesaplandı ve ölçüldü. Teorik ve deneysel sonuçlar karşılaştırıldı. Sonuçlar uyumlu bulundu.",
                    IsExportable = false // İndirilemez
                }
            );
        }
    }
}
