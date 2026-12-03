using System.Text;

namespace YMH219_ImageClassifier;

public static class SonucDosyasi
{
    // Ayraç noktalı virgül: Türkçe Excel virgülü ondalık ayracı olarak kullanıyor.
    // UTF-8 BOM'lu yazılıyor, yoksa Excel Türkçe harfleri bozuk gösteriyor.
    public static void CsvKaydet(string yol, List<DosyaTahmini> sonuclar)
    {
        using (StreamWriter yazici = new StreamWriter(yol, false, new UTF8Encoding(true)))
        {
            yazici.WriteLine("Dosya;Tahmin;Güven (%);Not");
            foreach (DosyaTahmini sonuc in sonuclar)
            {
                string guven = "";
                if (sonuc.Basarili)
                {
                    guven = (sonuc.Guven * 100).ToString("0.0");
                }
                yazici.WriteLine(Alan(sonuc.DosyaAdi) + ";" + Alan(sonuc.Tahmin) + ";" + guven + ";" + Alan(sonuc.Hata));
            }
        }
    }

    // İçinde ; ya da " geçen değeri tırnak içine alır
    static string Alan(string deger)
    {
        if (deger.Contains(';') || deger.Contains('"'))
        {
            return "\"" + deger.Replace("\"", "\"\"") + "\"";
        }
        return deger;
    }
}
