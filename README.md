# YMH219 - Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme)

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi ek uygulama ödevi kapsamında geliştirilmiş; notların JSON serileştirme (`System.Text.Json`) ile kalıcı olarak saklanmasını sağlayan, dosya işlemleri (`System.IO`, `StreamWriter`) ile `.txt` formatında dışa aktarım sunan bir Windows Forms masaüstü uygulamasıdır.

---

## 🚀 Proje Amacı ve Açıklaması
Bu uygulamanın temel amacı; nesne yönelimli programlama (OOP) ilkeleri ile dosya girdi/çıktı (File I/O) ve veri serileştirme (Serialization) tekniklerini birleştirmektir. Uygulama:
- Kullanıcının başlık, içerik ve kategoriye sahip notlar oluşturmasını, listelemesini, düzenlemesini ve silmesini (CRUD) sağlar.
- Notları JSON formatında `notes.json` dosyasına serileştirerek kaydeder; uygulama kapatılıp açılsa dahi verilerin kaybolmamasını garanti eder.
- İstenen bir notun biçimlendirilmiş düz metin (`.txt`) olarak bilgisayara aktarılmasını sağlar.
- Başlığa veya içeriğe göre anlık arama ve kategoriye göre filtreleme imkanı sunar.

---

## 🛠️ Kullanılan Teknolojiler
- **Programlama Dili:** C# 13 / .NET 10.0 (veya .NET 8.0)
- **Platform:** Windows Forms (WinForms Desktop)
- **Serileştirme:** `System.Text.Json` (JsonSerializer, JsonSerializerOptions)
- **Dosya İşlemleri:** `System.IO` (`File`, `StreamWriter`, `Path`)
- **Koleksiyonlar:** `System.Collections.Generic.List<Note>`
- **Sürüm Kontrolü:** Git & GitHub

---

## 💻 Kurulum ve Çalıştırma Adımları

1. **Depoyu Klonlayın:**
   ```bash
   git clone https://github.com/EcenurUner/YMH219-NotepadApp.git
   ```
2. **Projeyi Açın:**
   - `YMH219-NotepadApp.sln` veya `.csproj` dosyasını **Visual Studio 2022 / 2026** ile açın.
3. **Çalıştırın:**
   - `F5` tuşuna basarak uygulamayı derleyin ve başlatın.
   - **➕ Yeni Not** butonu ile not oluşturabilir, **💾 Notu Kaydet** ile JSON dosyasına yazdırabilir, **📤 .TXT Olarak Dışa Aktar** ile metin belgesi olarak dışa aktarabilirsiniz.

---

## ✨ Uygulamanın Temel Özellikleri ve OOP Mimarisi

Proje, sorumlulukların ayrılığı ve modüler nesne tabanlı mimariye uygun olarak 3 temel katmandan oluşmaktadır:

- **`Note.cs` (Veri Modeli):** Her bir notun kimliği (`Guid Id`), başlığı (`string Title`), metni (`string Content`), kategorisi (`string Category`), oluşturulma tarihi (`CreatedAt`) ve son düzenleme tarihi (`UpdatedAt`) özelliklerini kapsülleyen veri modelidir.
- **`NoteManager.cs` (Yönetim & Serileştirme Servisi):** Bellekteki `List<Note>` koleksiyonunu yönetir. `System.Text.Json` ile notları `notes.json` dosyasına girintili (indented) olarak serileştirir (`SaveNotes`), uygulama açılışında otomatik deserileştirir (`LoadNotes`), LINQ ile arama/filtreleme yapar ve `StreamWriter` kullanarak notu başlık ve tarih şablonuyla `.txt` dosyasına yazar (`ExportNoteToTxt`).
- **`Form1.cs` (Kullanıcı Arayüzü & Olay Yönetimi):** Arama kutusu (`TextBox`), kategori seçicileri (`ComboBox`), not listesi (`ListBox`), zengin metin editörü (`RichTextBox`), canlı kelime/karakter sayacı ve durum çubuğu ile kullanıcı etkileşimini yöneten form sınıfıdır.

---

## 📸 Ekran Görüntüleri

### 1. Not Listeleme, Kategori ve Düzenleme Ekranı
Notların listelenmesi, kategori etiketleri, seçilen notun detayları ve kelime/karakter sayacı:
![Not Listeleme ve Düzenleme](screenshot1.png)

### 2. .TXT Formatında Dışa Aktarma (File I/O)
Seçilen notun `StreamWriter` kullanılarak başarıyla `.txt` formatında diske aktarılması:
![TXT Olarak Dışa Aktarma](screenshot2.png)

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları
- Mevcut versiyonda dışa aktarma düz metin (`.txt`) formatında yapılmaktadır; gelecek sürümlerde PDF veya HTML dışa aktarma desteği eklenebilir.
- Notlara parola koyma ve şifreli serileştirme (Encryption) özelliği eklenebilir.

---

## 👤 Öğrenci Bilgileri
- **Ad Soyad:** Ecenur Üner
- **Öğrenci No:** [250541078]
- **Ders:** Nesne Tabanlı Programlama (YMH 219)