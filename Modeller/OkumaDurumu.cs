namespace SpeechApp.Modeller;

/// <summary>Metin okuyucunun içinde bulunduğu durum.</summary>
public enum OkumaDurumu
{
    /// <summary>Okuma yapılmıyor.</summary>
    Hazir,

    /// <summary>Metin okunuyor.</summary>
    Okunuyor,

    /// <summary>Okuma geçici olarak duraklatıldı.</summary>
    Duraklatildi
}
