namespace YMH219_ImageClassifier;

public partial class TopluTahminForm : Form
{
    public TopluTahminForm(string klasor, List<DosyaTahmini> sonuclar)
    {
        InitializeComponent();

        int basarili = 0;
        foreach (DosyaTahmini sonuc in sonuclar)
        {
            ListViewItem satir = new ListViewItem(sonuc.DosyaAdi);
            if (sonuc.Basarili)
            {
                satir.SubItems.Add(sonuc.Tahmin);
                satir.SubItems.Add(sonuc.Guven.ToString("P1"));
                satir.SubItems.Add("");
                basarili++;
            }
            else
            {
                satir.SubItems.Add("-");
                satir.SubItems.Add("-");
                satir.SubItems.Add(sonuc.Hata);
                satir.ToolTipText = sonuc.Hata;
                satir.ForeColor = Color.Firebrick;
            }
            lvSonuclar.Items.Add(satir);
        }

        lblKlasor.Text = "Klasör: " + klasor;
        lblOzet.Text = sonuclar.Count + " dosya: " + basarili + " tahmin edildi, "
            + (sonuclar.Count - basarili) + " dosya açılamadı.";
    }

    private void btnKapat_Click(object sender, EventArgs e)
    {
        Close();
    }
}
