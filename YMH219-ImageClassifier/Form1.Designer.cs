namespace YMH219_ImageClassifier;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        picGoruntu = new PictureBox();
        btnGoruntuSec = new Button();
        btnKlasorTahmin = new Button();
        grpSonuc = new GroupBox();
        lblTahmin = new Label();
        lblGuven = new Label();
        prgGuven = new ProgressBar();
        lblSkorlar = new Label();
        lvSkorlar = new ListView();
        colSinif = new ColumnHeader();
        colOlasilik = new ColumnHeader();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        openFileDialog1 = new OpenFileDialog();
        folderBrowserDialog1 = new FolderBrowserDialog();
        ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
        grpSonuc.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // picGoruntu
        //
        picGoruntu.BackColor = Color.White;
        picGoruntu.BorderStyle = BorderStyle.FixedSingle;
        picGoruntu.Location = new Point(12, 12);
        picGoruntu.Name = "picGoruntu";
        picGoruntu.Size = new Size(480, 400);
        picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
        picGoruntu.TabIndex = 0;
        picGoruntu.TabStop = false;
        //
        // btnGoruntuSec
        //
        btnGoruntuSec.Location = new Point(12, 424);
        btnGoruntuSec.Name = "btnGoruntuSec";
        btnGoruntuSec.Size = new Size(150, 40);
        btnGoruntuSec.TabIndex = 1;
        btnGoruntuSec.Text = "Görüntü Seç";
        btnGoruntuSec.UseVisualStyleBackColor = true;
        btnGoruntuSec.Click += btnGoruntuSec_Click;
        //
        // btnKlasorTahmin
        //
        btnKlasorTahmin.Location = new Point(172, 424);
        btnKlasorTahmin.Name = "btnKlasorTahmin";
        btnKlasorTahmin.Size = new Size(150, 40);
        btnKlasorTahmin.TabIndex = 4;
        btnKlasorTahmin.Text = "Klasörü Tahmin Et";
        btnKlasorTahmin.UseVisualStyleBackColor = true;
        btnKlasorTahmin.Click += btnKlasorTahmin_Click;
        //
        // grpSonuc
        //
        grpSonuc.Controls.Add(lblTahmin);
        grpSonuc.Controls.Add(lblGuven);
        grpSonuc.Controls.Add(prgGuven);
        grpSonuc.Controls.Add(lblSkorlar);
        grpSonuc.Controls.Add(lvSkorlar);
        grpSonuc.Location = new Point(508, 12);
        grpSonuc.Name = "grpSonuc";
        grpSonuc.Size = new Size(380, 452);
        grpSonuc.TabIndex = 2;
        grpSonuc.TabStop = false;
        grpSonuc.Text = "Tahmin Sonucu";
        //
        // lblTahmin
        //
        lblTahmin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTahmin.Location = new Point(16, 32);
        lblTahmin.Name = "lblTahmin";
        lblTahmin.Size = new Size(348, 32);
        lblTahmin.TabIndex = 0;
        lblTahmin.Text = "Tahmin: -";
        //
        // lblGuven
        //
        lblGuven.Location = new Point(16, 72);
        lblGuven.Name = "lblGuven";
        lblGuven.Size = new Size(348, 23);
        lblGuven.TabIndex = 1;
        lblGuven.Text = "Güven: -";
        //
        // prgGuven
        //
        prgGuven.Location = new Point(16, 98);
        prgGuven.Name = "prgGuven";
        prgGuven.Size = new Size(348, 23);
        prgGuven.TabIndex = 2;
        //
        // lblSkorlar
        //
        lblSkorlar.AutoSize = true;
        lblSkorlar.Location = new Point(16, 140);
        lblSkorlar.Name = "lblSkorlar";
        lblSkorlar.Size = new Size(139, 15);
        lblSkorlar.TabIndex = 3;
        lblSkorlar.Text = "Tüm sınıfların skorları:";
        //
        // lvSkorlar
        //
        lvSkorlar.Columns.AddRange(new ColumnHeader[] { colSinif, colOlasilik });
        lvSkorlar.FullRowSelect = true;
        lvSkorlar.GridLines = true;
        lvSkorlar.Location = new Point(16, 162);
        lvSkorlar.Name = "lvSkorlar";
        lvSkorlar.Size = new Size(348, 272);
        lvSkorlar.TabIndex = 4;
        lvSkorlar.UseCompatibleStateImageBehavior = false;
        lvSkorlar.View = View.Details;
        //
        // colSinif
        //
        colSinif.Text = "Sınıf";
        colSinif.Width = 200;
        //
        // colOlasilik
        //
        colOlasilik.Text = "Olasılık";
        colOlasilik.Width = 120;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.Location = new Point(0, 478);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(900, 22);
        statusStrip1.SizingGrip = false;
        statusStrip1.TabIndex = 3;
        statusStrip1.Text = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(98, 17);
        lblDurum.Text = "Bir görüntü seçin.";
        //
        // openFileDialog1
        //
        openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar|*.*";
        openFileDialog1.Title = "Görüntü Seç";
        //
        // folderBrowserDialog1
        //
        folderBrowserDialog1.Description = "Tahmin edilecek resimlerin bulunduğu klasörü seçin";
        folderBrowserDialog1.UseDescriptionForTitle = true;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Controls.Add(picGoruntu);
        Controls.Add(btnGoruntuSec);
        Controls.Add(btnKlasorTahmin);
        Controls.Add(grpSonuc);
        Controls.Add(statusStrip1);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Görüntü Sınıflandırıcı - ML.NET";
        Shown += Form1_Shown;
        ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
        grpSonuc.ResumeLayout(false);
        grpSonuc.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox picGoruntu;
    private Button btnGoruntuSec;
    private Button btnKlasorTahmin;
    private GroupBox grpSonuc;
    private Label lblTahmin;
    private Label lblGuven;
    private ProgressBar prgGuven;
    private Label lblSkorlar;
    private ListView lvSkorlar;
    private ColumnHeader colSinif;
    private ColumnHeader colOlasilik;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private OpenFileDialog openFileDialog1;
    private FolderBrowserDialog folderBrowserDialog1;
}
