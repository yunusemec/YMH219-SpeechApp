using System.Globalization;
using System.Speech.Recognition;
using SpeechApp.Modeller;

namespace SpeechApp.Servisler;

/// <summary>
/// Mikrofondan gelen konuşmayı metne çeviren servis (Speech-To-Text).
/// <see cref="SpeechRecognitionEngine"/> sınıfını sarmalar ve sonuçları
/// olaylarla bildirir. Arayüzden bağımsızdır.
/// </summary>
public class KonusmaTanimlayici : IDisposable
{
    private SpeechRecognitionEngine? _motor;
    private bool _atildi;

    /// <summary>Şu anda dinleniyor mu?</summary>
    public bool Dinliyor { get; private set; }

    /// <summary>Kullanılan tanıyıcının adı (ör. "Microsoft Speech Recognizer 8.0 for Windows (English - US)").</summary>
    public string TanimlayiciAdi { get; private set; } = string.Empty;

    /// <summary>Kullanılan tanıyıcının dili (ör. en-US).</summary>
    public string TanimlayiciDili { get; private set; } = string.Empty;

    /// <summary>Bir cümle tanındığında tetiklenir.</summary>
    public event EventHandler<TanimaSonucu>? SonucHazir;

    /// <summary>Söylenen anlaşılamadığında tetiklenir.</summary>
    public event EventHandler? Anlasilamadi;

    /// <summary>Dinleme durumu değiştiğinde tetiklenir.</summary>
    public event EventHandler? DurumDegisti;

    /// <summary>
    /// Sistemde yüklü konuşma tanıyıcı var mı?
    /// </summary>
    public static bool TanimlayiciVarMi()
    {
        try
        {
            return SpeechRecognitionEngine.InstalledRecognizers().Count > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>Yüklü tanıyıcıların adlarını döndürür.</summary>
    public static IReadOnlyList<string> YukluTanimlayicilar()
    {
        try
        {
            return SpeechRecognitionEngine.InstalledRecognizers()
                .Select(t => $"{t.Name} ({t.Culture.Name})")
                .ToList();
        }
        catch (Exception)
        {
            return Array.Empty<string>();
        }
    }

    /// <summary>
    /// Dinlemeyi başlatır. Gerekirse tanıma motorunu kurar.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Yüklü tanıyıcı yoksa veya mikrofon bulunamazsa.
    /// </exception>
    public void Baslat()
    {
        if (Dinliyor)
        {
            return;
        }

        if (_motor is null)
        {
            _motor = MotorKur();
        }

        // Mikrofon yoksa burada InvalidOperationException fırlatılır.
        _motor.SetInputToDefaultAudioDevice();
        _motor.RecognizeAsync(RecognizeMode.Multiple);

        Dinliyor = true;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Dinlemeyi durdurur.</summary>
    public void Durdur()
    {
        if (!Dinliyor || _motor is null)
        {
            return;
        }

        _motor.RecognizeAsyncCancel();
        Dinliyor = false;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Tanıma motorunu dikte dil bilgisiyle hazırlar.</summary>
    private SpeechRecognitionEngine MotorKur()
    {
        List<RecognizerInfo> tanimlayicilar = SpeechRecognitionEngine.InstalledRecognizers().ToList();
        if (tanimlayicilar.Count == 0)
        {
            throw new InvalidOperationException(
                "Bilgisayarda yüklü bir konuşma tanıyıcı bulunamadı. "
                + "Windows Ayarlar > Saat ve Dil > Konuşma bölümünden konuşma tanıma dil paketi kurulmalıdır.");
        }

        // Öncelik sırası: İngilizce (ABD) -> sistem dili -> ilk tanıyıcı
        RecognizerInfo secilen =
            tanimlayicilar.FirstOrDefault(t => t.Culture.Name.Equals("en-US", StringComparison.OrdinalIgnoreCase))
            ?? tanimlayicilar.FirstOrDefault(t => t.Culture.Equals(CultureInfo.CurrentUICulture))
            ?? tanimlayicilar[0];

        TanimlayiciAdi = secilen.Name;
        TanimlayiciDili = secilen.Culture.Name;

        var motor = new SpeechRecognitionEngine(secilen);

        // Dikte dil bilgisi: serbest konuşmayı metne çevirir.
        motor.LoadGrammar(new DictationGrammar());

        motor.SpeechRecognized += Motor_SpeechRecognized;
        motor.SpeechRecognitionRejected += Motor_SpeechRecognitionRejected;

        return motor;
    }

    private void Motor_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.Result?.Text))
        {
            return;
        }

        SonucHazir?.Invoke(this, new TanimaSonucu(e.Result.Text, e.Result.Confidence));
    }

    private void Motor_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
    {
        Anlasilamadi?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Tanıma motorunu serbest bırakır.</summary>
    public void Dispose()
    {
        if (_atildi)
        {
            return;
        }

        _atildi = true;
        if (_motor is not null)
        {
            try
            {
                _motor.RecognizeAsyncCancel();
            }
            catch (Exception)
            {
                // Kapanış sırasındaki hatalar yok sayılır.
            }

            _motor.SpeechRecognized -= Motor_SpeechRecognized;
            _motor.SpeechRecognitionRejected -= Motor_SpeechRecognitionRejected;
            _motor.Dispose();
            _motor = null;
        }

        Dinliyor = false;
        GC.SuppressFinalize(this);
    }
}
