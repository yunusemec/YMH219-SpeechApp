using System.Speech.Synthesis;
using SpeechApp.Modeller;

namespace SpeechApp.Servisler;

/// <summary>
/// Metni sesli okuyan servis (Text-To-Speech).
/// <see cref="SpeechSynthesizer"/> sınıfını sarmalar; arayüzden bağımsızdır
/// ve durum değişikliklerini olaylarla bildirir.
/// </summary>
public class MetinOkuyucu : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();
    private bool _atildi;

    /// <summary>Okuyucunun o anki durumu.</summary>
    public OkumaDurumu Durum { get; private set; } = OkumaDurumu.Hazir;

    /// <summary>Sistemde yüklü ve kullanılabilir seslerin adları.</summary>
    public IReadOnlyList<string> KullanilabilirSesler { get; }

    /// <summary>Hiç ses yüklü değilse true.</summary>
    public bool SesYok => KullanilabilirSesler.Count == 0;

    /// <summary>Durum değiştiğinde tetiklenir.</summary>
    public event EventHandler? DurumDegisti;

    /// <summary>Okuma tamamlandığında (veya iptal edildiğinde) tetiklenir.</summary>
    public event EventHandler<string>? OkumaBitti;

    /// <summary>Okunmakta olan kelime değiştiğinde tetiklenir (ilerleme göstergesi için).</summary>
    public event EventHandler<int>? IlerlemeDegisti;

    public MetinOkuyucu()
    {
        _sentezleyici.SetOutputToDefaultAudioDevice();

        KullanilabilirSesler = _sentezleyici.GetInstalledVoices()
            .Where(s => s.Enabled)
            .Select(s => s.VoiceInfo.Name)
            .ToList();

        _sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;
        _sentezleyici.SpeakProgress += Sentezleyici_SpeakProgress;
    }

    /// <summary>Kullanılacak sesi ada göre seçer.</summary>
    /// <returns>Ses bulunup seçildiyse true.</returns>
    public bool SesSec(string sesAdi)
    {
        if (string.IsNullOrWhiteSpace(sesAdi))
        {
            return false;
        }

        try
        {
            _sentezleyici.SelectVoice(sesAdi);
            return true;
        }
        catch (ArgumentException)
        {
            // Ses artık kullanılabilir değil.
            return false;
        }
    }

    /// <summary>
    /// Okuma hızını ayarlar.
    /// </summary>
    /// <param name="hiz">-10 (en yavaş) ile 10 (en hızlı) arası.</param>
    public void HiziAyarla(int hiz)
    {
        _sentezleyici.Rate = Math.Clamp(hiz, -10, 10);
    }

    /// <summary>Ses yüksekliğini ayarlar (0-100).</summary>
    public void SesSeviyesiniAyarla(int seviye)
    {
        _sentezleyici.Volume = Math.Clamp(seviye, 0, 100);
    }

    /// <summary>
    /// Verilen metni arka planda okumaya başlar.
    /// </summary>
    /// <exception cref="ArgumentException">Metin boşsa.</exception>
    public void Oku(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            throw new ArgumentException("Okunacak metin boş olamaz.", nameof(metin));
        }

        // Önceki okuma varsa iptal edilir.
        _sentezleyici.SpeakAsyncCancelAll();
        _sentezleyici.Resume();

        _sentezleyici.SpeakAsync(metin);
        DurumuDegistir(OkumaDurumu.Okunuyor);
    }

    /// <summary>Okumayı duraklatır.</summary>
    public void Duraklat()
    {
        if (Durum != OkumaDurumu.Okunuyor)
        {
            return;
        }

        _sentezleyici.Pause();
        DurumuDegistir(OkumaDurumu.Duraklatildi);
    }

    /// <summary>Duraklatılmış okumayı sürdürür.</summary>
    public void Devam()
    {
        if (Durum != OkumaDurumu.Duraklatildi)
        {
            return;
        }

        _sentezleyici.Resume();
        DurumuDegistir(OkumaDurumu.Okunuyor);
    }

    /// <summary>Okumayı tamamen durdurur.</summary>
    public void Durdur()
    {
        if (Durum == OkumaDurumu.Hazir)
        {
            return;
        }

        // Duraklatılmışken iptal edebilmek için önce devam ettirilir.
        _sentezleyici.Resume();
        _sentezleyici.SpeakAsyncCancelAll();
        DurumuDegistir(OkumaDurumu.Hazir);
    }

    private void Sentezleyici_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        DurumuDegistir(OkumaDurumu.Hazir);
        OkumaBitti?.Invoke(this, e.Cancelled ? "Okuma durduruldu." : "Okuma tamamlandı.");
    }

    private void Sentezleyici_SpeakProgress(object? sender, SpeakProgressEventArgs e)
    {
        IlerlemeDegisti?.Invoke(this, e.CharacterPosition + e.CharacterCount);
    }

    private void DurumuDegistir(OkumaDurumu yeni)
    {
        if (Durum == yeni)
        {
            return;
        }

        Durum = yeni;
        DurumDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Sentezleyiciyi serbest bırakır.</summary>
    public void Dispose()
    {
        if (_atildi)
        {
            return;
        }

        _atildi = true;
        try
        {
            _sentezleyici.SpeakAsyncCancelAll();
        }
        catch (Exception)
        {
            // Kapanış sırasındaki hatalar yok sayılır.
        }

        _sentezleyici.SpeakCompleted -= Sentezleyici_SpeakCompleted;
        _sentezleyici.SpeakProgress -= Sentezleyici_SpeakProgress;
        _sentezleyici.Dispose();
        GC.SuppressFinalize(this);
    }
}
