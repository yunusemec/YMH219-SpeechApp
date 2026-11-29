# YMH219 - Metin Okuma ve Konuşma Tanıma (SpeechApp)

`System.Speech` kütüphanesini kullanan, iki yönlü konuşma uygulaması:

1. **Metin Okuma (TTS)** — yazılan metni seçilen sesle, ayarlanabilir hızda sesli okur.
2. **Konuşma Tanıma (STT)** — mikrofondan gelen konuşmayı metne çevirir.

Ders: YMH219 Nesne Tabanlı Programlama — olay tabanlı programlama, `IDisposable`
ile kaynak yönetimi ve farklı iş parçacığından arayüz güncelleme.

## Kullanılan teknolojiler

| Teknoloji | Sürüm / Not |
| --- | --- |
| C# | 12 |
| .NET | 8.0 (`net8.0-windows`) |
| Windows Forms | `UseWindowsForms=true` |
| **System.Speech** (NuGet) | **8.0.0** |
| `SpeechSynthesizer` | Metin okuma |
| `SpeechRecognitionEngine` + `DictationGrammar` | Konuşma tanıma |

## Kurulum ve çalıştırma

### `dotnet` komut satırı ile

```bash
git clone https://github.com/yunusemec/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet restore
dotnet build
dotnet run
```

### Visual Studio ile

1. `SpeechApp.csproj` dosyasını Visual Studio 2022 ile açın.
2. NuGet paketleri otomatik geri yüklenir (`System.Speech`).
3. `F5` ile çalıştırın.

> Gereksinimler: Windows, .NET 8 SDK, ses çıkışı (TTS için) ve mikrofon (STT için).

### Sistemdeki ses ve tanıyıcıları görmek için

```powershell
Add-Type -AssemblyName System.Speech; (New-Object System.Speech.Synthesis.SpeechSynthesizer).GetInstalledVoices() | ForEach-Object { $_.VoiceInfo.Name }
```

```powershell
Add-Type -AssemblyName System.Speech; [System.Speech.Recognition.SpeechRecognitionEngine]::InstalledRecognizers() | ForEach-Object { "$($_.Name) - $($_.Culture.Name)" }
```

## Temel özellikler

**Metin Okuma (TTS)**

- `SpeakAsync` ile arka planda okuma (arayüz donmaz)
- **Duraklat / Devam** (`Pause` / `Resume`) — düğme metni duruma göre değişir
- **Durdur** (`SpeakAsyncCancelAll`) ve **Metni Temizle**
- Yüklü seslerin `ComboBox` ile seçilmesi (`GetInstalledVoices`)
- Okuma hızının `TrackBar` ile ayarlanması (-10 … +10)
- `SpeakCompleted` olayı ile okuma bitince durumun güncellenmesi

**Konuşma Tanıma (STT)**

- `SpeechRecognitionEngine` + `DictationGrammar` ile serbest dikte
- `SetInputToDefaultAudioDevice()` ve `RecognizeAsync(RecognizeMode.Multiple)` ile sürekli dinleme
- Sonuçlar hem birleşik metin alanına hem de **zaman damgalı + güven skorlu** geçmiş listesine yazılır
- `SpeechRecognitionRejected` ile "anlaşılamadı" bildirimi

**Ortak**

- Aktif işlem göstergesi: **HAZIR** (gri) / **OKUNUYOR...** (mavi) / **DURAKLATILDI** (sarı) / **DİNLENİYOR...** (yeşil)
- Mikrofon yoksa veya yüklü tanıyıcı yoksa anlaşılır Türkçe hata; uygulama çökmez
- Form kapanırken `Dispose` ile `SpeechSynthesizer` ve `SpeechRecognitionEngine` serbest bırakılır
- **İsteğe bağlı:** tanınan metni `.txt` dosyasına kaydetme
- **İsteğe bağlı:** "Tanınanı Seslendir" — tanınan metni okuma kutusuna taşıyıp sesli okur
  (iki servisi birlikte kullanır)

## Sınıf yapısı

| Sınıf | Sorumluluk |
| --- | --- |
| `Modeller.OkumaDurumu` | `enum`: `Hazir`, `Okunuyor`, `Duraklatildi` |
| `Modeller.TanimaSonucu` | Tanınan metin + güven skoru + zaman. `ToString()` ezmesiyle liste satırı üretir |
| `Servisler.MetinOkuyucu` | `SpeechSynthesizer` sarmalayıcısı. `Oku`, `Duraklat`, `Devam`, `Durdur`, `SesSec`, `HiziAyarla`. `DurumDegisti`, `OkumaBitti`, `IlerlemeDegisti` olayları. `IDisposable` |
| `Servisler.KonusmaTanimlayici` | `SpeechRecognitionEngine` sarmalayıcısı. `Baslat`, `Durdur`, yüklü tanıyıcı denetimi. `SonucHazir`, `Anlasilamadi`, `DurumDegisti` olayları. `IDisposable` |
| `AnaForm` | Yalnızca arayüz: düğmeler, listeler, durum göstergesi, hata mesajları, dosyaya kaydetme |
| `Program` | Giriş noktası ve genel hata yakalayıcı |

Her iki servis de arayüzden bağımsızdır; form onların olaylarına abone olur ve
gelen bildirimleri `BeginInvoke` ile arayüz iş parçacığına taşır:

```csharp
private void GuvenliCalistir(Action islem)
{
    if (IsDisposed || Disposing) { return; }
    if (InvokeRequired) { BeginInvoke(islem); return; }
    islem();
}
```

## Ekran görüntüleri

**Açılış ekranı — HAZIR durumu, yüklü ses ve tanıyıcı bilgisi**

![Ana ekran](screenshots/01-ana-ekran.png)

**Metin okunurken — mavi OKUNUYOR göstergesi**

![Metin okunuyor](screenshots/02-metin-okunuyor.png)

**Okuma duraklatıldığında — düğme "Devam Et" olur**

![Duraklatıldı](screenshots/03-okuma-duraklatildi.png)

**Dinleme açıkken — yeşil DİNLENİYOR göstergesi**

![Dinleniyor](screenshots/04-dinleniyor.png)

**Konuşma tanıma sonuçları — zaman damgası ve güven skoruyla**

![Tanıma sonuçları](screenshots/05-konusma-tanima-sonuclari.png)

> Son görüntüde üstteki okuma kutusunda tanınan metnin bulunmasının nedeni,
> "Tanınanı Seslendir" düğmesinin tanınan metni okuma kutusuna taşımasıdır.

## Bilinen sınırlamalar / geliştirme notları

- **`System.Speech` konuşma tanıma Türkçeyi desteklemez.** Kullanılan tanıyıcı,
  Windows'ta yüklü olan dildir; bu bilgisayarda `MS-1033-80-DESK (en-US)`.
  Bu yüzden **İngilizce konuşulmalıdır**.
- Ekran görüntüsündeki güven skorlarının düşük olmasının nedeni budur: Türkçe
  aksanlı İngilizce konuşma, en-US modeli için zordur. Uygulama yine de her
  sonucu güven skoruyla birlikte listeler; eşik koymak isteyen bu skoru kullanabilir.
- Daha iyi tanıma için Windows **Ayarlar → Saat ve Dil → Konuşma** bölümünden
  ek dil paketleri kurulabilir; uygulama yüklü tüm tanıyıcıları listeler ve
  en-US'u önceliklendirir.
- Metin okuma için yalnızca Windows'ta yüklü SAPI sesleri kullanılabilir
  (bu bilgisayarda Microsoft David ve Microsoft Zira, ikisi de en-US). Türkçe
  metinler bu seslerle İngilizce telaffuzla okunur.
- `System.Speech` yalnızca Windows'ta çalışır; proje bu yüzden `net8.0-windows` hedefler.
- Tanıma geçmişi bellekte tutulur; uygulama kapanınca silinir (kaydetmek için
  ".txt Olarak Kaydet" kullanılmalıdır).

## Öğrenci

**Yunus Emeç** — **235541044** — YMH219 Nesne Tabanlı Programlama
