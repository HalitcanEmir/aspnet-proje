# 📊 Laboratuvar Rapor Yönetim Sistemi

ASP.NET Core MVC ile geliştirilmiş, Excel export özellikli laboratuvar rapor yönetim sistemi.

## 🚀 Özellikler

- ✅ Laboratuvar raporlarını listeleme
- ✅ **Word'e aktarma** (DocX ile) - **Pages ile açılabilir** 📄
- ✅ Excel'e aktarma (ClosedXML ile) 📊
- ✅ Responsive tasarım (Bootstrap 5)
- ✅ InMemory veritabanı (test için)

## 📦 Kullanılan Teknolojiler

- **ASP.NET Core 10.0** - Web framework
- **Entity Framework Core** - ORM
- **DocX 5.0.0** - Word belgesi oluşturma (Pages ile uyumlu)
- **ClosedXML 0.105.0** - Excel oluşturma
- **Bootstrap 5** - UI framework
- **InMemory Database** - Test için geçici veritabanı

## 🏃‍♂️ Projeyi Çalıştırma

### 1. Gereksinimler
- .NET 10.0 SDK

### 2. Çalıştırma
```bash
cd /Users/halitcanemir/aspnetproje/LabReportApp
dotnet run
```

### 3. Tarayıcıda Açma
Tarayıcınızda şu adrese gidin:
```
https://localhost:5001
```
veya
```
http://localhost:5000
```

## 📱 Kullanım

1. **Raporları Görüntüleme**
   - Ana sayfada "📊 Raporlar" menüsüne tıklayın
   - Tüm laboratuvar raporları tablo halinde gösterilecektir

2. **Word'e Aktarma (Pages için)** 📄
   - Raporlar sayfasında sağ üstteki **"📄 Word'e Aktar (Pages)"** butonuna tıklayın
   - Word dosyası (.docx) otomatik olarak indirilecektir
   - **Bu dosyayı Pages ile açabilirsiniz!**
   - Dosya adı: `LaboratuvarRaporlari_20260112153045.docx` formatında olacaktır

3. **Excel'e Aktarma** 📊
   - Raporlar sayfasında **"📊 Excel'e Aktar"** butonuna tıklayın
   - Excel dosyası otomatik olarak indirilecektir
   - Dosya adı: `LaboratuvarRaporlari_20260112153045.xlsx` formatında olacaktır

## 📂 Proje Yapısı

```
LabReportApp/
├── Controllers/
│   ├── HomeController.cs
│   └── ReportsController.cs         # Excel export action'ı burada
├── Data/
│   └── ApplicationDbContext.cs      # EF Core DbContext
├── Models/
│   ├── LabReport.cs                 # Rapor modeli
│   └── ErrorViewModel.cs
├── Views/
│   ├── Reports/
│   │   └── Index.cshtml             # Raporlar listesi + Excel butonu
│   ├── Shared/
│   │   └── _Layout.cshtml
│   └── Home/
└── Program.cs                       # Uygulama başlangıç noktası
```

## 🔧 Kendi Projenize Uyarlama

### 1. Gerçek Veritabanı Kullanma

**Program.cs** dosyasını güncelleyin:

```csharp
// InMemory yerine SQL Server kullanmak için:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

**appsettings.json** dosyasına connection string ekleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LabReportDb;Trusted_Connection=True;"
  }
}
```

### 2. Migration Oluşturma

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Kendi Modelinizi Kullanma

- `Models/LabReport.cs` dosyasını kendi ihtiyaçlarınıza göre güncelleyin
- `Controllers/ReportsController.cs` içindeki Excel kolonlarını modelinize göre ayarlayın
- `Views/Reports/Index.cshtml` içindeki tablo kolonlarını güncelleyin

## 📄 Word Çıktısı (Pages Uyumlu)

Word dosyası şu özelliklere sahip:
- ✅ **Pages ile açılabilir ve düzenlenebilir**
- ✅ Başlık (büyük, kalın, ortalanmış)
- ✅ Tarih/saat damgası
- ✅ Profesyonel tablo tasarımı
- ✅ Ortalanmış hücreler
- ✅ Özet bilgi (toplam rapor sayısı)
- ✅ .docx formatı (universal)

## 📊 Excel Çıktısı

Excel dosyası şu özelliklere sahip:
- ✅ Başlık satırı (kalın, mavi arka plan)
- ✅ Otomatik kolon genişliği
- ✅ Kenarlıklar
- ✅ Tarih formatı (dd.MM.yyyy)
- ✅ Hücre hizalama

## 🎨 Excel Stilini Özelleştirme

`ReportsController.cs` içindeki `ExportToExcel` action'ında:

```csharp
// Renk değiştirme
headerRange.Style.Fill.BackgroundColor = XLColor.LightGreen;

// Font boyutu
headerRange.Style.Font.FontSize = 14;

// Hücre hizalama
worksheet.Cell(row, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
```

## 📝 Örnek Veriler

Proje 5 örnek rapor ile başlar:
- Ali Yılmaz - Asit Baz Titrasyonu
- Ayşe Demir - Ohm Kanunu
- Mehmet Kaya - Newton'un Hareket Kanunları
- Fatma Öztürk - Kimyasal Reaksiyonlar
- Ahmet Çelik - Elektrik Devreleri

## 🐛 Sorun Giderme

### Port zaten kullanılıyor
```bash
# Farklı port kullanmak için:
dotnet run --urls="http://localhost:5500"
```

### NuGet paketleri yüklenemiyor
```bash
dotnet restore
```

### Değişiklikler yansımıyor
```bash
dotnet clean
dotnet build
```

## 📚 İleri Okuma

- [ClosedXML Dokümantasyonu](https://github.com/ClosedXML/ClosedXML)
- [ASP.NET Core MVC](https://learn.microsoft.com/en-us/aspnet/core/mvc/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)

## 📄 Lisans

Bu proje eğitim amaçlı oluşturulmuştur.
