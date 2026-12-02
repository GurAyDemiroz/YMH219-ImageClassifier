namespace YMH219_ImageClassifier;

public partial class Form1 : Form
{
    Siniflandirici? siniflandirici;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Shown(object sender, EventArgs e)
    {
        lblDurum.Text = "Model yükleniyor...";
        statusStrip1.Refresh();
        Cursor = Cursors.WaitCursor;

        string modelYolu = Path.Combine(Application.StartupPath, "Model", "model.zip");
        try
        {
            siniflandirici = new Siniflandirici(modelYolu);
            lblDurum.Text = "Model yüklendi (" + siniflandirici.Siniflar.Length + " sınıf). Bir görüntü seçin.";
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message, "Model yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Model yüklenemedi.";
        }
        Cursor = Cursors.Default;
    }

    private void btnGoruntuSec_Click(object sender, EventArgs e)
    {
        if (openFileDialog1.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        string yol = openFileDialog1.FileName;
        Bitmap resim;
        try
        {
            resim = GoruntuDosyasi.Ac(yol);
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message, "Görüntü açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Görüntü açılamadı: " + Path.GetFileName(yol);
            return;
        }

        if (picGoruntu.Image != null)
        {
            picGoruntu.Image.Dispose();
        }
        picGoruntu.Image = resim;
        lblDurum.Text = "Görüntü açıldı: " + Path.GetFileName(yol) + " (" + resim.Width + "x" + resim.Height + ")";
        TahminYap(resim);
    }

    void TahminYap(Bitmap resim)
    {
        if (siniflandirici == null)
        {
            MessageBox.Show("Model yüklenemediği için tahmin yapılamıyor.", "Tahmin yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Cursor = Cursors.WaitCursor;
        TahminSonucu sonuc = siniflandirici.Tahmin(resim);
        Cursor = Cursors.Default;

        float guven = sonuc.EnYuksekSkor();
        lblTahmin.Text = "Tahmin: " + sonuc.TahminEtiket;
        lblGuven.Text = "Güven: " + guven.ToString("P1");
        prgGuven.Value = (int)(guven * 100);
        SkorlariListele(siniflandirici.Siniflar, sonuc.Skorlar);
    }

    void SkorlariListele(string[] siniflar, float[] skorlar)
    {
        string[] adlar = (string[])siniflar.Clone();
        float[] siraliSkorlar = (float[])skorlar.Clone();
        Array.Sort(siraliSkorlar, adlar);

        lvSkorlar.Items.Clear();
        for (int i = siraliSkorlar.Length - 1; i >= 0; i--)
        {
            ListViewItem satir = new ListViewItem(adlar[i]);
            satir.SubItems.Add(siraliSkorlar[i].ToString("P1"));
            lvSkorlar.Items.Add(satir);
        }
    }
}
