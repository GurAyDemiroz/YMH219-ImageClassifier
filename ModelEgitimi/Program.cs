namespace ModelEgitimi;

class Program
{
    static void Main(string[] args)
    {
        string veriKlasoru = "veri";
        if (args.Length > 0)
        {
            veriKlasoru = args[0];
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
    }
}
