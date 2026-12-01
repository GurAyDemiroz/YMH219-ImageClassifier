namespace YMH219_ImageClassifier;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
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
    }
}
