using Microsoft.ML.Data;

namespace ModelEgitimi;

class Program
{
    static void Main(string[] args)
    {
        string veriKlasoru = "veri";
        string modelYolu = "model.zip";
        if (args.Length > 0)
        {
            veriKlasoru = args[0];
        }
        if (args.Length > 1)
        {
            modelYolu = args[1];
        }

        VeriSeti veriSeti = new VeriSeti(veriKlasoru);
        try
        {
            veriSeti.Oku();
        }
        catch (Exception hata)
        {
            Console.WriteLine("Hata: " + hata.Message);
            return;
        }

        Console.WriteLine("------------ Veri Seti ------------");
        foreach (string etiket in veriSeti.Etiketler)
        {
            Console.WriteLine(etiket.PadRight(15) + veriSeti.ResimSayisi(etiket) + " resim");
        }
        Console.WriteLine("Toplam: " + veriSeti.Goruntuler.Count + " resim, " + veriSeti.Etiketler.Count + " sınıf");

        ModelEgitici egitici = new ModelEgitici(20, 0.2);
        try
        {
            Console.WriteLine();
            Console.WriteLine("------------ Eğitim ------------");
            Console.WriteLine("Ortam: " + Environment.OSVersion + ", " + Environment.ProcessorCount + " çekirdek (CPU)");
            egitici.VeriyiHazirla(veriSeti);
            Console.WriteLine("Eğitim: " + egitici.EgitimResimSayisi + " resim, test: " + egitici.TestResimSayisi + " resim");
            Console.WriteLine("Resimler işleniyor, bu birkaç dakika sürebilir...");
            egitici.Egit();
            Console.WriteLine("Eğitim süresi: " + (int)egitici.EgitimSuresi.TotalMinutes + " dk " + egitici.EgitimSuresi.Seconds + " sn");

            Console.WriteLine();
            Console.WriteLine("------------ Test Sonucu ------------");
            MulticlassClassificationMetrics sonuc = egitici.Degerlendir();
            Console.WriteLine("Doğruluk: " + sonuc.MicroAccuracy.ToString("P2"));
            Console.WriteLine("Sınıfların ortalama doğruluğu: " + sonuc.MacroAccuracy.ToString("P2"));
            Console.WriteLine(sonuc.ConfusionMatrix.GetFormattedConfusionTable());

            egitici.Kaydet(modelYolu);
            Console.WriteLine("Model kaydedildi: " + Path.GetFullPath(modelYolu));
        }
        catch (Exception hata)
        {
            Console.WriteLine("Hata: " + hata.Message);
        }
    }
}
