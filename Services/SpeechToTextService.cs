using System.Globalization;
using System.Speech.Recognition;
using YMH219_SpeechApp.Models;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// System.Speech.Recognition tabanlı Speech-to-Text (Sesten Metne) servisi.
/// </summary>
public class SpeechToTextService : IDisposable
{
    private SpeechRecognitionEngine? _engine;
    public bool IsListening { get; private set; }
    public string ActiveRecognizerName { get; private set; } = "Yok";

    public event Action<TranscriptEntry>? SpeechRecognized;
    public event Action<string>? SpeechHypothesized;
    public event Action<string>? ErrorOccurred;

    /// <summary>
    /// Sistemde yüklü konuşma tanıma motorlarını listeler.
    /// </summary>
    public static List<RecognizerInfo> GetInstalledRecognizers()
    {
        try
        {
            return SpeechRecognitionEngine.InstalledRecognizers().ToList();
        }
        catch
        {
            return new List<RecognizerInfo>();
        }
    }

    /// <summary>
    /// Mikrofonu ve konuşma tanıma motorunu başlatır.
    /// </summary>
    public void StartListening(RecognizerInfo? preferredRecognizer = null)
    {
        if (IsListening)
            return;

        List<RecognizerInfo> recognizers = GetInstalledRecognizers();
        if (recognizers.Count == 0)
        {
            throw new InvalidOperationException(
                "Sistemde yüklü bir Windows Konuşma Tanıma (Speech Recognition) motoru bulunamadı.\n" +
                "Lütfen Windows Ayarları > Zaman ve Dil > Konuşma bölümünden bir konuşma dili paketi yükleyin.");
        }

        RecognizerInfo selected = preferredRecognizer
            ?? recognizers.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName.Equals("tr", StringComparison.OrdinalIgnoreCase))
            ?? recognizers.FirstOrDefault(r => r.Culture.Name.Equals("en-US", StringComparison.OrdinalIgnoreCase))
            ?? recognizers[0];

        DisposeEngine();

        try
        {
            _engine = new SpeechRecognitionEngine(selected);
            ActiveRecognizerName = $"{selected.Description} ({selected.Culture.Name})";

            // Serbest dikte grameri ekle
            var dictation = new DictationGrammar();
            _engine.LoadGrammar(dictation);

            _engine.SpeechRecognized += OnSpeechRecognized;
            _engine.SpeechHypothesized += OnSpeechHypothesized;
            _engine.RecognizeCompleted += OnRecognizeCompleted;

            try
            {
                _engine.SetInputToDefaultAudioDevice();
            }
            catch (Exception micEx)
            {
                DisposeEngine();
                throw new InvalidOperationException(
                    $"Varsayılan mikrofon aygıtına erişilemedi. Mikrofonun bağlı ve izinlerin açık olduğundan emin olun.\nDetay: {micEx.Message}",
                    micEx);
            }

            _engine.RecognizeAsync(RecognizeMode.Multiple);
            IsListening = true;
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            DisposeEngine();
            throw new InvalidOperationException(
                $"Konuşma tanıma başlatılırken hata oluştu: {ex.Message}", ex);
        }
    }

    public void StopListening()
    {
        if (!IsListening || _engine == null)
            return;

        try
        {
            _engine.RecognizeAsyncCancel();
        }
        catch
        {
            // Durdurma hatası göz ardı edilir
        }
        finally
        {
            IsListening = false;
        }
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        if (e.Result == null || string.IsNullOrWhiteSpace(e.Result.Text))
            return;

        var entry = new TranscriptEntry(DateTime.Now, e.Result.Text, e.Result.Confidence);
        SpeechRecognized?.Invoke(entry);
    }

    private void OnSpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
    {
        if (e.Result != null && !string.IsNullOrWhiteSpace(e.Result.Text))
        {
            SpeechHypothesized?.Invoke(e.Result.Text);
        }
    }

    private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        if (e.Error != null)
        {
            IsListening = false;
            ErrorOccurred?.Invoke($"Konuşma tanıma kesildi: {e.Error.Message}");
        }
    }

    private void DisposeEngine()
    {
        if (_engine != null)
        {
            try
            {
                _engine.RecognizeAsyncCancel();
                _engine.Dispose();
            }
            catch { }
            _engine = null;
        }
        IsListening = false;
    }

    public void Dispose()
    {
        DisposeEngine();
    }
}
