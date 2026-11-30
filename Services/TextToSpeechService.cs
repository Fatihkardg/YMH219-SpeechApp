using System.Speech.Synthesis;

namespace YMH219_SpeechApp.Services;

/// <summary>
/// System.Speech.Synthesis tabanlı Text-to-Speech (Metinden Sese) servisi.
/// </summary>
public class TextToSpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synthesizer;

    public SynthesizerState State => _synthesizer.State;

    public event Action<SynthesizerState>? StateChanged;
    public event Action? SpeakCompleted;

    public TextToSpeechService()
    {
        _synthesizer = new SpeechSynthesizer();
        _synthesizer.SetOutputToDefaultAudioDevice();
        _synthesizer.StateChanged += (_, e) => StateChanged?.Invoke(e.State);
        _synthesizer.SpeakCompleted += (_, _) => SpeakCompleted?.Invoke();
    }

    /// <summary>
    /// Sistemde yüklü ve etkin seslerin adlarını döndürür.
    /// </summary>
    public List<string> GetInstalledVoiceNames()
    {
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
        if (string.IsNullOrWhiteSpace(voiceName))
            return;

        _synthesizer.SelectVoice(voiceName);
    }

    /// <summary>
    /// Konuşma hızını ayarlar (-10 ile +10 arası).
    /// </summary>
    public void SetRate(int rate)
    {
        _synthesizer.Rate = Math.Clamp(rate, -10, 10);
    }

    /// <summary>
    /// Ses düzeyini ayarlar (0 ile 100 arası).
    /// </summary>
    public void SetVolume(int volume)
    {
        _synthesizer.Volume = Math.Clamp(volume, 0, 100);
    }

    public void SpeakAsync(string text)
    {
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
        if (_synthesizer.State == SynthesizerState.Speaking)
        {
            _synthesizer.Pause();
        }
    }

    public void Resume()
    {
        if (_synthesizer.State == SynthesizerState.Paused)
        {
            _synthesizer.Resume();
        }
    }

    public void Stop()
    {
        _synthesizer.SpeakAsyncCancelAll();
    }

    public void Dispose()
    {
        try
        {
            _synthesizer.SpeakAsyncCancelAll();
            _synthesizer.Dispose();
        }
        catch
        {
            // Kapanış sırasında hata yutulur
        }
    }
}
