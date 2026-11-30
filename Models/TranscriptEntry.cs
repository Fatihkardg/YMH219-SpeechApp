namespace YMH219_SpeechApp.Models;

/// <summary>
/// Konuşma tanıma (Speech-to-Text) sonucunda oluşan zaman damgalı metin kaydı.
/// </summary>
public class TranscriptEntry
{
    public DateTime Timestamp { get; }
    public string Text { get; }
    public float Confidence { get; }

    public TranscriptEntry(DateTime timestamp, string text, float confidence)
    {
        Timestamp = timestamp;
        Text = text;
        Confidence = confidence;
    }

    public string ToFormattedLine()
    {
        return $"[{Timestamp:HH:mm:ss}] (Güven: {Confidence:P0}) {Text}";
    }

    public override string ToString() => ToFormattedLine();
}
