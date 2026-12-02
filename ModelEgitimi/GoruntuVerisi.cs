namespace ModelEgitimi;

public class GoruntuVerisi
{
    public string Yol { get; set; }
    public string Etiket { get; set; }

    public GoruntuVerisi(string yol, string etiket)
    {
        this.Yol = yol;
        this.Etiket = etiket;
    }
}
