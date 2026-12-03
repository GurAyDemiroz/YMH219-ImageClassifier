namespace YMH219_ImageClassifier;

// Toplu tahminde bir dosyanın sonucu. Dosya açılamazsa Hata dolu, Tahmin boş kalır.
public class DosyaTahmini
{
    public string DosyaAdi { get; set; } = "";
    public string Tahmin { get; set; } = "";
    public float Guven { get; set; }
    public string Hata { get; set; } = "";

    public bool Basarili
    {
        get { return Hata == ""; }
    }
}
