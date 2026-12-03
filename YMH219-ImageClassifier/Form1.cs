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
            MessageBox.Show(HataMetni(hata), "Model yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Model yüklenemedi. Görüntüler açılabilir ama tahmin yapılamaz.";
            btnKlasorTahmin.Enabled = false;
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

    private void btnKlasorTahmin_Click(object sender, EventArgs e)
    {
        if (siniflandirici == null)
        {
            return;
        }
        if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        string klasor = folderBrowserDialog1.SelectedPath;
        List<string> dosyalar;
        try
        {
            dosyalar = GoruntuDosyasi.KlasordekiResimler(klasor);
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message, "Klasör okunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (dosyalar.Count == 0)
        {
            MessageBox.Show("Seçilen klasörde jpg, jpeg, png ya da bmp dosyası yok.", "Toplu tahmin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        List<DosyaTahmini> sonuclar = new List<DosyaTahmini>();
        Cursor = Cursors.WaitCursor;
        for (int i = 0; i < dosyalar.Count; i++)
        {
            lblDurum.Text = "Tahmin ediliyor: " + (i + 1) + "/" + dosyalar.Count + " " + Path.GetFileName(dosyalar[i]);
            statusStrip1.Refresh();

            DosyaTahmini satir = new DosyaTahmini();
            satir.DosyaAdi = Path.GetFileName(dosyalar[i]);
            try
            {
                using (Bitmap resim = GoruntuDosyasi.Ac(dosyalar[i]))
                {
                    TahminSonucu sonuc = siniflandirici.Tahmin(resim);
                    satir.Tahmin = sonuc.TahminEtiket;
                    satir.Guven = sonuc.EnYuksekSkor();
                }
            }
            catch (Exception hata)
            {
                // Bir dosya açılamazsa diğerlerine devam et
                satir.Hata = hata.Message;
            }
            sonuclar.Add(satir);
        }
        Cursor = Cursors.Default;
        lblDurum.Text = dosyalar.Count + " dosya tahmin edildi: " + klasor;

        TopluTahminForm sonucFormu = new TopluTahminForm(klasor, sonuclar);
        sonucFormu.ShowDialog(this);
        sonucFormu.Dispose();
    }

    void TahminYap(Bitmap resim)
    {
        SonucuTemizle();
        if (siniflandirici == null)
        {
            MessageBox.Show("Model yüklenemediği için tahmin yapılamıyor.", "Tahmin yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        TahminSonucu sonuc;
        Cursor = Cursors.WaitCursor;
        try
        {
            sonuc = siniflandirici.Tahmin(resim);
        }
        catch (Exception hata)
        {
            MessageBox.Show(HataMetni(hata), "Tahmin yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Tahmin yapılamadı.";
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
        }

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

    void SonucuTemizle()
    {
        lblTahmin.Text = "Tahmin: -";
        lblGuven.Text = "Güven: -";
        prgGuven.Value = 0;
        lvSkorlar.Items.Clear();
    }

    // Asıl sebep çoğu zaman iç hatada yazıyor (ör. TensorFlow DLL'i yüklenemedi)
    string HataMetni(Exception hata)
    {
        string metin = hata.Message;
        Exception? ic = hata.InnerException;
        while (ic != null)
        {
            metin += "\n\nAyrıntı: " + ic.Message;
            ic = ic.InnerException;
        }
        return metin;
    }
}
