namespace YMH219_ImageClassifier;

public static class GoruntuDosyasi
{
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
