namespace SpeechApp.Modeller;

/// <summary>Konuşma tanıma motorundan dönen tek bir sonucu temsil eder.</summary>
public class TanimaSonucu
{
    /// <summary>Tanınan metin.</summary>
    public string Metin { get; }

    /// <summary>Motorun güven skoru (0.0 - 1.0).</summary>
    public float Guven { get; }

    /// <summary>Sonucun alındığı an.</summary>
    public DateTime Zaman { get; }

    /// <summary>Güven skorunun yüzde olarak gösterimi.</summary>
    public string GuvenMetni => $"%{Guven * 100:0}";

    /// <summary>Zamanın HH:mm:ss biçimindeki gösterimi.</summary>
    public string ZamanMetni => Zaman.ToString("HH:mm:ss");

    public TanimaSonucu(string metin, float guven, DateTime? zaman = null)
    {
        Metin = metin ?? string.Empty;
        Guven = guven;
        Zaman = zaman ?? DateTime.Now;
    }

    /// <summary>Listede gösterilecek tek satırlık metin.</summary>
    public override string ToString()
    {
        return $"[{ZamanMetni}] (güven {GuvenMetni})  {Metin}";
    }
}
