using System.Speech.Recognition;
using System.Speech.Synthesis;
using YMH219_SpeechApp.Models;
using YMH219_SpeechApp.Services;

namespace YMH219_SpeechApp;

/// <summary>
/// Çift yönlü Text-to-Speech (TTS) ve Speech-to-Text (STT) Windows Forms ana penceresi.
/// </summary>
public class MainForm : Form
{
    private readonly TextToSpeechService _ttsService = new();
    private readonly SpeechToTextService _sttService = new();
    private readonly TranscriptFileService _fileService = new();
    private readonly List<TranscriptEntry> _transcriptEntries = new();
    private List<RecognizerInfo> _installedRecognizers = new();

    private readonly Label _lblActiveStatus;
    private readonly Label _lblStatusDetail;

    // TTS Kontrolleri
    private readonly RichTextBox _rtbTtsInput;
    private readonly ComboBox _cmbVoices;
    private readonly TrackBar _trkRate;
    private readonly Label _lblRateValue;
    private readonly TrackBar _trkVolume;
    private readonly Label _lblVolumeValue;
    private readonly Button _btnTtsStart;
    private readonly Button _btnTtsPauseResume;
    private readonly Button _btnTtsStop;
    private readonly Button _btnTtsClear;

    // STT Kontrolleri
    private readonly ComboBox _cmbRecognizers;
    private readonly Button _btnSttStart;
    private readonly Button _btnSttStop;
    private readonly Button _btnSttClear;
    private readonly Button _btnSttSave;
    private readonly Label _lblLiveHypothesis;
    private readonly RichTextBox _rtbSttOutput;
    private readonly ListBox _lstHistory;

    public MainForm()
    {
        Text = "YMH 219 - Speech-to-Text & Text-to-Speech Uygulaması";
        ClientSize = new Size(980, 640);
        MinimumSize = new Size(940, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(244, 246, 250);
        Font = new Font("Segoe UI", 9.5f);

        // Üst aktif işlem göstergesi
        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = Color.FromArgb(28, 37, 54)
        };

        _lblActiveStatus = new Label
        {
            Text = "● HAZIR",
            BackColor = Color.FromArgb(52, 73, 94),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(14, 12),
            Size = new Size(235, 34)
        };

        _lblStatusDetail = new Label
        {
            Text = "Metinden sese (TTS) veya mikrofondan metne (STT) işlemini seçebilirsiniz.",
            ForeColor = Color.FromArgb(215, 224, 236),
            Font = new Font("Segoe UI", 9.2f),
            AutoSize = false,
            Location = new Point(265, 13),
            Size = new Size(695, 32),
            TextAlign = ContentAlignment.MiddleLeft
        };

        headerPanel.Controls.Add(_lblActiveStatus);
        headerPanel.Controls.Add(_lblStatusDetail);

        // === SOL BÖLÜM: TEXT-TO-SPEECH ===
        var grpTts = new GroupBox
        {
            Text = "Text-to-Speech (Metinden Sese)",
            Location = new Point(14, 70),
            Size = new Size(468, 556),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            BackColor = Color.White
        };

        var lblTtsText = new Label
        {
            Text = "Seslendirilecek Metin:",
            Location = new Point(14, 28),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };

        _rtbTtsInput = new RichTextBox
        {
            Location = new Point(14, 52),
            Size = new Size(440, 235),
            Font = new Font("Segoe UI", 10f),
            Text = "Merhaba! Bu uygulama Nesne Tabanlı Programlama dersi kapsamında geliştirilmiş metinden sese ve sesten metne dönüşüm aracıdır."
        };

        var lblVoice = new Label
        {
            Text = "Ses Seçimi:",
            Location = new Point(14, 300),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };

        _cmbVoices = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(105, 296),
            Width = 349,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };
        _cmbVoices.SelectedIndexChanged += OnVoiceChanged;

        var lblRate = new Label
        {
            Text = "Konuşma Hızı:",
            Location = new Point(14, 342),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };

        _lblRateValue = new Label
        {
            Text = "0",
            Location = new Point(402, 342),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
        };

        _trkRate = new TrackBar
        {
            Minimum = -10,
            Maximum = 10,
            Value = 0,
            TickFrequency = 2,
            Location = new Point(112, 336),
            Width = 280
        };
        _trkRate.ValueChanged += (_, _) =>
        {
            _ttsService.SetRate(_trkRate.Value);
            _lblRateValue.Text = _trkRate.Value.ToString();
        };

        var lblVolume = new Label
        {
            Text = "Ses Düzeyi:",
            Location = new Point(14, 392),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };

        _lblVolumeValue = new Label
        {
            Text = "100%",
            Location = new Point(402, 392),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold)
        };

        _trkVolume = new TrackBar
        {
            Minimum = 0,
            Maximum = 100,
            Value = 100,
            TickFrequency = 10,
            Location = new Point(112, 386),
            Width = 280
        };
        _trkVolume.ValueChanged += (_, _) =>
        {
            _ttsService.SetVolume(_trkVolume.Value);
            _lblVolumeValue.Text = $"{_trkVolume.Value}%";
        };

        _btnTtsStart = CreateButton("▶ Başlat (Oku)", new Point(14, 448), new Size(212, 40), Color.FromArgb(39, 174, 96));
        _btnTtsStart.Click += OnTtsStartClick;

        _btnTtsPauseResume = CreateButton("⏸ Duraklat", new Point(242, 448), new Size(212, 40), Color.FromArgb(243, 156, 18));
        _btnTtsPauseResume.Enabled = false;
        _btnTtsPauseResume.Click += OnTtsPauseResumeClick;

        _btnTtsStop = CreateButton("■ Durdur", new Point(14, 498), new Size(212, 40), Color.FromArgb(192, 57, 43));
        _btnTtsStop.Enabled = false;
        _btnTtsStop.Click += OnTtsStopClick;

        _btnTtsClear = CreateButton("Temizle", new Point(242, 498), new Size(212, 40), Color.FromArgb(127, 140, 141));
        _btnTtsClear.Click += (_, _) => _rtbTtsInput.Clear();

        grpTts.Controls.AddRange(new Control[]
        {
            lblTtsText, _rtbTtsInput, lblVoice, _cmbVoices,
            lblRate, _trkRate, _lblRateValue,
            lblVolume, _trkVolume, _lblVolumeValue,
            _btnTtsStart, _btnTtsPauseResume, _btnTtsStop, _btnTtsClear
        });

        // === SAĞ BÖLÜM: SPEECH-TO-TEXT ===
        var grpStt = new GroupBox
        {
            Text = "Speech-to-Text (Sesten Metne)",
            Location = new Point(496, 70),
            Size = new Size(470, 556),
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            BackColor = Color.White
        };

        var lblRec = new Label
        {
            Text = "Tanıma Motoru:",
            Location = new Point(14, 30),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };

        _cmbRecognizers = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(120, 26),
            Width = 336,
            Font = new Font("Segoe UI", 9f, FontStyle.Regular)
        };

        _btnSttStart = CreateButton("🎙 Dinlemeyi Başlat", new Point(14, 64), new Size(214, 38), Color.FromArgb(41, 128, 185));
        _btnSttStart.Click += OnSttStartClick;

        _btnSttStop = CreateButton("■ Dinlemeyi Durdur", new Point(242, 64), new Size(214, 38), Color.FromArgb(192, 57, 43));
        _btnSttStop.Enabled = false;
        _btnSttStop.Click += OnSttStopClick;

        _lblLiveHypothesis = new Label
        {
            Text = "Anlık Algılama: —",
            Location = new Point(14, 110),
            Size = new Size(442, 22),
            ForeColor = Color.FromArgb(41, 128, 185),
            Font = new Font("Segoe UI", 9f, FontStyle.Italic)
        };

        var lblSttOut = new Label
        {
            Text = "Dönüştürülen Metin:",
            Location = new Point(14, 136),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };

        _rtbSttOutput = new RichTextBox
        {
            Location = new Point(14, 158),
            Size = new Size(442, 165),
            Font = new Font("Segoe UI", 10f)
        };

        var lblHist = new Label
        {
            Text = "Zaman Damgalı Tanıma Geçmişi:",
            Location = new Point(14, 332),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Regular)
        };

        _lstHistory = new ListBox
        {
            Location = new Point(14, 354),
            Size = new Size(442, 134),
            Font = new Font("Consolas", 9f),
            HorizontalScrollbar = true
        };

        _btnSttClear = CreateButton("Temizle", new Point(14, 498), new Size(214, 40), Color.FromArgb(127, 140, 141));
        _btnSttClear.Click += (_, _) =>
        {
            _rtbSttOutput.Clear();
            _lstHistory.Items.Clear();
            _transcriptEntries.Clear();
            _lblLiveHypothesis.Text = "Anlık Algılama: —";
        };

        _btnSttSave = CreateButton("💾 .txt Kaydet", new Point(242, 498), new Size(214, 40), Color.FromArgb(39, 174, 96));
        _btnSttSave.Click += OnSttSaveClick;

        grpStt.Controls.AddRange(new Control[]
        {
            lblRec, _cmbRecognizers,
            _btnSttStart, _btnSttStop, _lblLiveHypothesis,
            lblSttOut, _rtbSttOutput, lblHist, _lstHistory,
            _btnSttClear, _btnSttSave
        });

        Controls.AddRange(new Control[] { headerPanel, grpTts, grpStt });

        LoadAudioDevicesAndVoices();
        WireServiceEvents();
    }

    private static Button CreateButton(string text, Point loc, Size size, Color color)
    {
        var btn = new Button
        {
            Text = text,
            Location = loc,
            Size = size,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private void LoadAudioDevicesAndVoices()
    {
        List<string> voices = _ttsService.GetInstalledVoiceNames();
        if (voices.Count > 0)
        {
            _cmbVoices.Items.AddRange(voices.ToArray());
            _cmbVoices.SelectedIndex = 0;
        }
        else
        {
            _cmbVoices.Items.Add("Yüklü TTS sesi bulunamadı");
            _cmbVoices.SelectedIndex = 0;
        }

        _installedRecognizers = SpeechToTextService.GetInstalledRecognizers();
        if (_installedRecognizers.Count > 0)
        {
            foreach (RecognizerInfo rec in _installedRecognizers)
            {
                _cmbRecognizers.Items.Add($"{rec.Description} ({rec.Culture.Name})");
            }
            _cmbRecognizers.SelectedIndex = 0;
        }
        else
        {
            _cmbRecognizers.Items.Add("Konuşma tanıma motoru yüklü değil");
            _cmbRecognizers.SelectedIndex = 0;
        }
    }

    private void WireServiceEvents()
    {
        _ttsService.StateChanged += state => SafeInvoke(() => OnTtsStateChanged(state));
        _ttsService.SpeakCompleted += () => SafeInvoke(() => OnTtsStateChanged(SynthesizerState.Ready));

        _sttService.SpeechRecognized += entry => SafeInvoke(() =>
        {
            _transcriptEntries.Add(entry);
            _lstHistory.Items.Add(entry.ToFormattedLine());
            _lstHistory.TopIndex = Math.Max(0, _lstHistory.Items.Count - 1);

            if (!string.IsNullOrEmpty(_rtbSttOutput.Text) && !_rtbSttOutput.Text.EndsWith(" "))
                _rtbSttOutput.AppendText(" ");
            _rtbSttOutput.AppendText(entry.Text);
            _lblLiveHypothesis.Text = "Anlık Algılama: (Tamamlandı)";
        });

        _sttService.SpeechHypothesized += text => SafeInvoke(() =>
        {
            _lblLiveHypothesis.Text = $"Anlık Algılama: {text}...";
        });

        _sttService.ErrorOccurred += err => SafeInvoke(() =>
        {
            _btnSttStart.Enabled = true;
            _btnSttStop.Enabled = false;
            SetActiveStatus("● HATA", Color.FromArgb(192, 57, 43), err);
            MessageBox.Show(err, "Konuşma Tanıma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private void OnVoiceChanged(object? sender, EventArgs e)
    {
        if (_cmbVoices.SelectedItem is string voiceName && !voiceName.StartsWith("Yüklü TTS"))
        {
            try { _ttsService.SelectVoice(voiceName); } catch { }
        }
    }

    private void OnTtsStartClick(object? sender, EventArgs e)
    {
        string text = _rtbTtsInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            MessageBox.Show("Lütfen seslendirilecek bir metin girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (_sttService.IsListening)
                OnSttStopClick(null, EventArgs.Empty);

            _ttsService.SpeakAsync(text);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Sesli okuma başlatılamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnTtsPauseResumeClick(object? sender, EventArgs e)
    {
        if (_ttsService.State == SynthesizerState.Speaking)
        {
            _ttsService.Pause();
        }
        else if (_ttsService.State == SynthesizerState.Paused)
        {
            _ttsService.Resume();
        }
    }

    private void OnTtsStopClick(object? sender, EventArgs e)
    {
        _ttsService.Stop();
    }

    private void OnTtsStateChanged(SynthesizerState state)
    {
        switch (state)
        {
            case SynthesizerState.Speaking:
                _btnTtsStart.Enabled = false;
                _btnTtsPauseResume.Enabled = true;
                _btnTtsPauseResume.Text = "⏸ Duraklat";
                _btnTtsStop.Enabled = true;
                SetActiveStatus("● SESLİ OKUMA AKTİF", Color.FromArgb(39, 174, 96), "Text-to-Speech motoru metni seslendiriyor...");
                break;

            case SynthesizerState.Paused:
                _btnTtsStart.Enabled = false;
                _btnTtsPauseResume.Enabled = true;
                _btnTtsPauseResume.Text = "▶ Devam Et";
                _btnTtsStop.Enabled = true;
                SetActiveStatus("● OKUMA DURAKLATILDI", Color.FromArgb(243, 156, 18), "Sesli okuma duraklatıldı. Devam Et veya Durdur seçebilirsiniz.");
                break;

            default:
                _btnTtsStart.Enabled = true;
                _btnTtsPauseResume.Enabled = false;
                _btnTtsPauseResume.Text = "⏸ Duraklat";
                _btnTtsStop.Enabled = false;
                if (!_sttService.IsListening)
                    SetActiveStatus("● HAZIR", Color.FromArgb(52, 73, 94), "İşlem tamamlandı. Yeni bir TTS veya STT işlemi başlatabilirsiniz.");
                break;
        }
    }

    private void OnSttStartClick(object? sender, EventArgs e)
    {
        try
        {
            _ttsService.Stop();
            RecognizerInfo? selected = _installedRecognizers.Count > 0 && _cmbRecognizers.SelectedIndex >= 0
                ? _installedRecognizers[_cmbRecognizers.SelectedIndex]
                : null;

            _sttService.StartListening(selected);
            _btnSttStart.Enabled = false;
            _btnSttStop.Enabled = true;
            SetActiveStatus("● MİKROFON DİNLENİYOR", Color.FromArgb(41, 128, 185), $"Aktif motor: {_sttService.ActiveRecognizerName}");
        }
        catch (Exception ex)
        {
            SetActiveStatus("● MİKROFON / SERVİS HATASI", Color.FromArgb(192, 57, 43), "Mikrofon veya konuşma tanıma motoruna erişilemedi.");
            MessageBox.Show(ex.Message, "Konuşma Tanıma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OnSttStopClick(object? sender, EventArgs e)
    {
        _sttService.StopListening();
        _btnSttStart.Enabled = true;
        _btnSttStop.Enabled = false;
        _lblLiveHypothesis.Text = "Anlık Algılama: —";
        SetActiveStatus("● HAZIR", Color.FromArgb(52, 73, 94), "Mikrofon dinleme durduruldu.");
    }

    private void OnSttSaveClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_rtbSttOutput.Text) && _transcriptEntries.Count == 0)
        {
            MessageBox.Show("Kaydedilecek metin bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"transcript_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            _fileService.SaveTranscript(sfd.FileName, _rtbSttOutput.Text, _transcriptEntries);
            MessageBox.Show($"Metin başarıyla kaydedildi:\n{sfd.FileName}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kaydetme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SetActiveStatus(string badgeText, Color badgeColor, string detail)
    {
        _lblActiveStatus.Text = badgeText;
        _lblActiveStatus.BackColor = badgeColor;
        _lblStatusDetail.Text = detail;
    }

    private void SafeInvoke(Action action)
    {
        if (IsDisposed)
            return;

        if (InvokeRequired)
            BeginInvoke(action);
        else
            action();
    }

    /// <summary>
    /// README dokümantasyonu için TTS ve STT durumlarından ekran görüntüsü üretir.
    /// </summary>
    public void CaptureScreenshots(string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        Show();

        // 1. TTS Aktif görünümü
        SetActiveStatus("● SESLİ OKUMA AKTİF", Color.FromArgb(39, 174, 96), "Text-to-Speech motoru metni seslendiriyor...");
        _btnTtsStart.Enabled = false;
        _btnTtsPauseResume.Enabled = true;
        _btnTtsStop.Enabled = true;
        Application.DoEvents();
        SaveFormBitmap(Path.Combine(outputDir, "tts_active.png"));

        // 2. STT Dinleme + Zaman damgalı çıktı görünümü
        _btnTtsStart.Enabled = true;
        _btnTtsPauseResume.Enabled = false;
        _btnTtsStop.Enabled = false;
        _btnSttStart.Enabled = false;
        _btnSttStop.Enabled = true;
        SetActiveStatus("● MİKROFON DİNLENİYOR", Color.FromArgb(41, 128, 185), "Aktif motor: Microsoft Speech Recognizer (en-US / tr-TR)");
        _lblLiveHypothesis.Text = "Anlık Algılama: Nesne tabanlı programlama...";

        var sample1 = new TranscriptEntry(DateTime.Now.AddSeconds(-18), "Hello this is a speech to text demonstration.", 0.94f);
        var sample2 = new TranscriptEntry(DateTime.Now.AddSeconds(-8), "Windows Forms application is recording voice input.", 0.91f);
        _transcriptEntries.Add(sample1);
        _transcriptEntries.Add(sample2);
        _lstHistory.Items.Add(sample1.ToFormattedLine());
        _lstHistory.Items.Add(sample2.ToFormattedLine());
        _rtbSttOutput.Text = sample1.Text + " " + sample2.Text;

        Application.DoEvents();
        SaveFormBitmap(Path.Combine(outputDir, "stt_active.png"));

        Close();
    }

    private void SaveFormBitmap(string path)
    {
        using var bmp = new Bitmap(Width, Height);
        DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _ttsService.Dispose();
        _sttService.Dispose();
        base.OnFormClosing(e);
    }
}
