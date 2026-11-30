# YMH219-SpeechApp

## Proje Adı ve Kısa Açıklama
**Speech-to-Text ve Text-to-Speech Uygulaması**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C#, Windows Forms ve `System.Speech` kütüphanesi kullanılarak geliştirilmiş çift yönlü ses-metin dönüşüm uygulamasıdır. Kullanıcı girdiği metni seçtiği ses, hız ve ses düzeyi ile okutabilir; mikrofondan alınan konuşmayı gerçek zamanlı olarak metne dönüştürüp `.txt` dosyasına kaydedebilir.

## Kullanılan Teknoloji / NuGet Paketleri
- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows`) / Windows Forms
- **NuGet Paketi:** `System.Speech` (`9.0.0`) — `SpeechSynthesizer` (TTS) ve `SpeechRecognitionEngine` (STT)

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adi>/YMH219-SpeechApp.git
   cd YMH219-SpeechApp
   ```
2. **Visual Studio ile:** `YMH219-SpeechApp.sln` dosyasını açın, NuGet paketlerinin geri yüklenmesini bekleyin ve `F5` ile çalıştırın.
3. **Komut satırı (.NET CLI) ile:**
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```

## Uygulamanın Temel Özellikleri
- **Text-to-Speech (Metinden Sese):**
  - `RichTextBox` içindeki metni sesli okuma (`Başlat`, `Duraklat / Devam Et`, `Durdur`, `Temizle`).
  - Sistemde yüklü sesler arasından seçim yapabilme (`ComboBox`).
  - Konuşma hızı (`-10` ile `+10`) ve ses düzeyi (`0%` - `100%`) ayarı (`TrackBar`).
- **Speech-to-Text (Sesten Metne):**
  - Mikrofon üzerinden sürekli konuşma tanıma (`Dinlemeyi Başlat` / `Dinlemeyi Durdur`).
  - Anlık konuşma tahmini (hypothesis) ve kesinleşen metnin metin kutusuna aktarılması.
  - Zaman damgalı ve güven skorlu tanıma geçmişi listesi (`ListBox`).
  - Dönüştürülen metni ve geçmişi `.txt` dosyasına kaydetme (`SaveFileDialog`).
- **Aktif İşlem Göstergesi:** Üst kısımda o an hangi işlemin aktif olduğu (`HAZIR`, `SESLİ OKUMA AKTİF`, `OKUMA DURAKLATILDI`, `MİKROFON DİNLENİYOR`) renkli rozetle gösterilir.
- **Hata Yönetimi:** Mikrofon veya Windows konuşma tanıma motoru bulunamadığında uygulama kapanmadan kullanıcıya anlaşılır hata mesajı gösterir.

## Ekran Görüntüleri

### Text-to-Speech (Sesli Okuma Aktif)
![Text-to-Speech Aktif](screenshots/tts_active.png)

### Speech-to-Text (Mikrofon Dinleme ve Zaman Damgalı Geçmiş)
![Speech-to-Text Aktif](screenshots/stt_active.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- `System.Speech.Recognition`, Windows'ta yüklü yerel konuşma tanıma dili paketlerini kullanır. Sistemde konuşma tanıma paketi kurulu değilse Windows Ayarları > Zaman ve Dil > Konuşma menüsünden uygun dil paketi (ör. İngilizce ABD) kurulmalıdır.
- Uygulama yalnızca Windows işletim sistemi üzerinde çalışır (`net10.0-windows`).

## Öğrenci Bilgileri
- **Adı Soyadı:** Fatih Karadağ
- **Öğrenci Numarası:** [Öğrenci Numaranızı Yazınız]
