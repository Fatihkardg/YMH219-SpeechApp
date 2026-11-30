using System.Speech.Synthesis;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// System.Speech.Synthesis tabanlı Text-to-Speech (Metinden Sese) servisi.
/// </summary>
public class TextToSpeechService : IDisposable
{
    private SpeechSynthesizer? _synthesizer;

    public bool IsAvailable => _synthesizer != null;
    public string? InitializationError { get; private set; }
    public SynthesizerState State => _synthesizer?.State ?? SynthesizerState.Ready;

    public event Action<SynthesizerState>? StateChanged;
    public event Action? SpeakCompleted;

    public TextToSpeechService()
    {
        try
        {
            _synthesizer = new SpeechSynthesizer();
            _synthesizer.SetOutputToDefaultAudioDevice();
            _synthesizer.StateChanged += (_, e) => StateChanged?.Invoke(e.State);
            _synthesizer.SpeakCompleted += (_, _) => SpeakCompleted?.Invoke();
        }
        catch (Exception ex)
        {
            InitializationError = $"Ses sentezleyici başlatılamadı: {ex.Message}";
            try { _synthesizer?.Dispose(); } catch { }
            _synthesizer = null;
        }
    }

    /// <summary>
    /// Sistemde yüklü ve etkin seslerin adlarını döndürür.
    /// </summary>
    public List<string> GetInstalledVoiceNames()
    {
        if (_synthesizer == null)
            return new List<string>();

        try
        {
            return _synthesizer
                .GetInstalledVoices()
                .Where(v => v.Enabled)
                .Select(v => v.VoiceInfo.Name)
                .ToList();
        }
        catch
        {
            return new List<string>();
        }
    }

    public void SelectVoice(string voiceName)
    {
        if (_synthesizer == null || string.IsNullOrWhiteSpace(voiceName))
            return;

        _synthesizer.SelectVoice(voiceName);
    }

    /// <summary>
    /// Konuşma hızını ayarlar (-10 ile +10 arası).
    /// </summary>
    public void SetRate(int rate)
    {
        if (_synthesizer == null)
            return;
        _synthesizer.Rate = Math.Clamp(rate, -10, 10);
    }

    /// <summary>
    /// Ses düzeyini ayarlar (0 ile 100 arası).
    /// </summary>
    public void SetVolume(int volume)
    {
        if (_synthesizer == null)
            return;
        _synthesizer.Volume = Math.Clamp(volume, 0, 100);
    }

    public void SpeakAsync(string text)
    {
        if (_synthesizer == null)
            throw new InvalidOperationException(InitializationError ?? "Text-to-Speech motoru kullanılamıyor.");

        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Okunacak metin boş olamaz.");

        if (_synthesizer.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
            return;
        }

        _synthesizer.SpeakAsyncCancelAll();
        _synthesizer.SpeakAsync(text);
    }

    public void Pause()
    {
        if (_synthesizer?.State == SynthesizerState.Speaking)
        {
            _synthesizer.Pause();
        }
    }

    public void Resume()
    {
        if (_synthesizer?.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
        }
    }

    public void Stop()
    {
        _synthesizer?.SpeakAsyncCancelAll();
    }

    public void Dispose()
    {
        try
        {
            _synthesizer?.SpeakAsyncCancelAll();
            _synthesizer?.Dispose();
        }
        catch
        {
            // Kapanış sırasında hata yutulur
        }
    }
}
