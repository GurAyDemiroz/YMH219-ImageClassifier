namespace ModelEgitimi;

public class VeriSeti
{
    List<GoruntuVerisi> goruntuler = new List<GoruntuVerisi>();
    List<string> etiketler = new List<string>();

    public string Klasor { get; private set; }

    public VeriSeti(string klasor)
    {
        this.Klasor = klasor;
    }

    public List<GoruntuVerisi> Goruntuler
    {
        get { return goruntuler; }
    }

    public List<string> Etiketler
    {
        get { return etiketler; }
    }

    public void Oku()
    {
        if (!Directory.Exists(Klasor))
        {
            throw new DirectoryNotFoundException("Veri klasörü bulunamadı: " + Path.GetFullPath(Klasor));
        }

        goruntuler.Clear();
        etiketler.Clear();

        foreach (string sinifKlasoru in Directory.GetDirectories(Klasor))
        {
            string etiket = Path.GetFileName(sinifKlasoru);
            int eklenen = 0;
            foreach (string dosya in Directory.GetFiles(sinifKlasoru))
            {
                if (ResimMi(dosya))
                {
                    goruntuler.Add(new GoruntuVerisi(dosya, etiket));
                    eklenen++;
                }
            }

            if (eklenen > 0)
            {
                etiketler.Add(etiket);
            }
        }

        if (etiketler.Count < 2)
        {
            throw new Exception("Eğitim için en az iki sınıf klasörü gerekli. Bulunan: " + etiketler.Count);
        }
    }

    public int ResimSayisi(string etiket)
    {
        int sayac = 0;
        foreach (GoruntuVerisi goruntu in goruntuler)
        {
            if (goruntu.Etiket == etiket)
            {
                sayac++;
            }
        }
        return sayac;
    }

    static bool ResimMi(string dosya)
    {
        string uzanti = Path.GetExtension(dosya).ToLowerInvariant();
        return uzanti == ".jpg" || uzanti == ".jpeg" || uzanti == ".png";
    }
}
