namespace YMH219_ImageClassifier;

public partial class TopluTahminForm : Form
{
    List<DosyaTahmini> sonuclar;

    public TopluTahminForm(string klasor, List<DosyaTahmini> sonuclar)
    {
        InitializeComponent();
        this.sonuclar = sonuclar;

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

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        if (saveFileDialog1.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            SonucDosyasi.CsvKaydet(saveFileDialog1.FileName, sonuclar);
            MessageBox.Show("Sonuçlar kaydedildi:\n" + saveFileDialog1.FileName, "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception hata)
        {
            // Dosya Excel'de açıksa ya da klasöre yazma izni yoksa buraya düşer
            MessageBox.Show("Dosya kaydedilemedi.\n\n" + hata.Message, "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnKapat_Click(object sender, EventArgs e)
    {
        Close();
    }
}
