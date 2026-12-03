namespace YMH219_ImageClassifier;

public static class GoruntuDosyasi
{
    static string[] uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

    // Alt klasörlere bakmaz, yalnız seçilen klasördeki resimleri ada göre sıralı döndürür
    public static List<string> KlasordekiResimler(string klasor)
    {
        List<string> resimler = new List<string>();
        foreach (string dosya in Directory.GetFiles(klasor))
        {
            string uzanti = Path.GetExtension(dosya).ToLowerInvariant();
            if (uzantilar.Contains(uzanti))
            {
                resimler.Add(dosya);
            }
        }
        resimler.Sort();
        return resimler;
    }

    public static Bitmap Ac(string yol)
    {
        if (!File.Exists(yol))
        {
            throw new FileNotFoundException("Dosya bulunamadı: " + yol);
        }

        try
        {
            using (FileStream akis = new FileStream(yol, FileMode.Open, FileAccess.Read))
            using (Image resim = Image.FromStream(akis))
            {
                return new Bitmap(resim);
            }
        }
        catch (ArgumentException)
        {
            throw new Exception("Seçilen dosya bir resim değil ya da bozuk: " + Path.GetFileName(yol));
        }
    }
}
