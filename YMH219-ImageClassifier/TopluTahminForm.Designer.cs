namespace YMH219_ImageClassifier;

partial class TopluTahminForm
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
        lblKlasor = new Label();
        lblOzet = new Label();
        lvSonuclar = new ListView();
        colDosya = new ColumnHeader();
        colTahmin = new ColumnHeader();
        colGuven = new ColumnHeader();
        colNot = new ColumnHeader();
        btnKaydet = new Button();
        btnKapat = new Button();
        saveFileDialog1 = new SaveFileDialog();
        SuspendLayout();
        //
        // lblKlasor
        //
        lblKlasor.AutoEllipsis = true;
        lblKlasor.Location = new Point(12, 12);
        lblKlasor.Name = "lblKlasor";
        lblKlasor.Size = new Size(676, 20);
        lblKlasor.TabIndex = 0;
        lblKlasor.Text = "Klasör:";
        //
        // lblOzet
        //
        lblOzet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblOzet.Location = new Point(12, 34);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(676, 20);
        lblOzet.TabIndex = 1;
        lblOzet.Text = "0 dosya";
        //
        // lvSonuclar
        //
        lvSonuclar.Columns.AddRange(new ColumnHeader[] { colDosya, colTahmin, colGuven, colNot });
        lvSonuclar.FullRowSelect = true;
        lvSonuclar.GridLines = true;
        lvSonuclar.Location = new Point(12, 62);
        lvSonuclar.Name = "lvSonuclar";
        lvSonuclar.ShowItemToolTips = true;
        lvSonuclar.Size = new Size(676, 340);
        lvSonuclar.TabIndex = 2;
        lvSonuclar.UseCompatibleStateImageBehavior = false;
        lvSonuclar.View = View.Details;
        //
        // colDosya
        //
        colDosya.Text = "Dosya";
        colDosya.Width = 210;
        //
        // colTahmin
        //
        colTahmin.Text = "Tahmin";
        colTahmin.Width = 130;
        //
        // colGuven
        //
        colGuven.Text = "Güven";
        colGuven.Width = 70;
        //
        // colNot
        //
        colNot.Text = "Not";
        colNot.Width = 240;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(12, 414);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(150, 34);
        btnKaydet.TabIndex = 3;
        btnKaydet.Text = "Sonuçları Kaydet";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnKapat
        //
        btnKapat.Location = new Point(568, 414);
        btnKapat.Name = "btnKapat";
        btnKapat.Size = new Size(120, 34);
        btnKapat.TabIndex = 4;
        btnKapat.Text = "Kapat";
        btnKapat.UseVisualStyleBackColor = true;
        btnKapat.Click += btnKapat_Click;
        //
        // saveFileDialog1
        //
        saveFileDialog1.DefaultExt = "csv";
        saveFileDialog1.FileName = "tahminler.csv";
        saveFileDialog1.Filter = "CSV Dosyası|*.csv";
        saveFileDialog1.Title = "Sonuçları Kaydet";
        //
        // TopluTahminForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(700, 460);
        Controls.Add(lblKlasor);
        Controls.Add(lblOzet);
        Controls.Add(lvSonuclar);
        Controls.Add(btnKaydet);
        Controls.Add(btnKapat);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "TopluTahminForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Toplu Tahmin Sonuçları";
        ResumeLayout(false);
    }

    #endregion

    private Label lblKlasor;
    private Label lblOzet;
    private ListView lvSonuclar;
    private ColumnHeader colDosya;
    private ColumnHeader colTahmin;
    private ColumnHeader colGuven;
    private ColumnHeader colNot;
    private Button btnKaydet;
    private Button btnKapat;
    private SaveFileDialog saveFileDialog1;
}
