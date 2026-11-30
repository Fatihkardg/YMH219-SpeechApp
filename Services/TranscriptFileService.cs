using System.Text;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// Konuşmadan metne dönüştürülen metinleri ve zaman damgalı kayıtları .txt dosyasına kaydeder.
/// </summary>
public class TranscriptFileService
{
    public void SaveTranscript(string filePath, string fullText, IEnumerable<TranscriptEntry> entries)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));

        using var writer = new StreamWriter(filePath, append: false, Encoding.UTF8);
        writer.WriteLine("=== YMH 219 - Speech-to-Text / Text-to-Speech Çıktısı ===");
        writer.WriteLine($"Tarih: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        writer.WriteLine(new string('-', 55));
        writer.WriteLine("Tam Metin:");
        writer.WriteLine(fullText);
        writer.WriteLine();
        writer.WriteLine("Zaman Damgalı Tanıma Geçmişi:");
        foreach (TranscriptEntry entry in entries)
        {
            writer.WriteLine(entry.ToFormattedLine());
        }
    }
}
