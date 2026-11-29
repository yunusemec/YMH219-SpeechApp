namespace SpeechApp;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;

    // --- Metin okuma (TTS) ---
    private GroupBox grpOkuma = null!;
    private TextBox txtOkunacak = null!;
    private Label lblSes = null!;
    private ComboBox cmbSesler = null!;
    private Label lblHiz = null!;
    private TrackBar trkHiz = null!;
    private Label lblHizDeger = null!;
    private Button btnOku = null!;
    private Button btnDuraklat = null!;
    private Button btnDurdur = null!;
    private Button btnTemizle = null!;

    // --- Konuşma tanıma (STT) ---
    private GroupBox grpTanima = null!;
    private Button btnDinlemeyiBaslat = null!;
    private Button btnDinlemeyiDurdur = null!;
    private Label lblTanimlayiciBilgi = null!;
    private TextBox txtTaninan = null!;
    private Label lblGecmis = null!;
    private ListBox lstTanimaGecmisi = null!;
    private Button btnTaninaniKaydet = null!;
    private Button btnTaninaniTemizle = null!;
    private Button btnTaninaniOku = null!;

    // --- Durum ---
    private Panel durumPanel = null!;
    private Label lblIslemDurumu = null!;
    private StatusStrip durumSeridi = null!;
    private ToolStripStatusLabel durumEtiketi = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();

            // Konuşma kaynakları her durumda serbest bırakılmalıdır.
            _okuyucu.Dispose();
            _tanimlayici.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        grpOkuma = new GroupBox();
        txtOkunacak = new TextBox();
        lblSes = new Label();
        cmbSesler = new ComboBox();
        lblHiz = new Label();
        trkHiz = new TrackBar();
        lblHizDeger = new Label();
        btnOku = new Button();
        btnDuraklat = new Button();
        btnDurdur = new Button();
        btnTemizle = new Button();
        grpTanima = new GroupBox();
        btnDinlemeyiBaslat = new Button();
        btnDinlemeyiDurdur = new Button();
        lblTanimlayiciBilgi = new Label();
        txtTaninan = new TextBox();
        lblGecmis = new Label();
        lstTanimaGecmisi = new ListBox();
        btnTaninaniKaydet = new Button();
        btnTaninaniTemizle = new Button();
        btnTaninaniOku = new Button();
        durumPanel = new Panel();
        lblIslemDurumu = new Label();
        durumSeridi = new StatusStrip();
        durumEtiketi = new ToolStripStatusLabel();

        ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
        SuspendLayout();

        // ---------- Durum paneli ----------
        durumPanel.Dock = DockStyle.Top;
        durumPanel.Height = 56;
        durumPanel.BackColor = Color.FromArgb(240, 242, 245);

        lblIslemDurumu.Text = "HAZIR";
        lblIslemDurumu.Location = new Point(14, 12);
        lblIslemDurumu.Size = new Size(856, 32);
        lblIslemDurumu.TextAlign = ContentAlignment.MiddleCenter;
        lblIslemDurumu.BackColor = Color.Gainsboro;
        lblIslemDurumu.ForeColor = Color.FromArgb(70, 70, 70);
        lblIslemDurumu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblIslemDurumu.BorderStyle = BorderStyle.FixedSingle;
        lblIslemDurumu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        durumPanel.Controls.Add(lblIslemDurumu);

        // ---------- Metin okuma grubu ----------
        grpOkuma.Text = "1) Metin Okuma (Text-To-Speech)";
        grpOkuma.Dock = DockStyle.Top;
        grpOkuma.Height = 250;
        grpOkuma.Padding = new Padding(12, 6, 12, 12);

        txtOkunacak.Location = new Point(16, 28);
        txtOkunacak.Size = new Size(852, 92);
        txtOkunacak.Multiline = true;
        txtOkunacak.ScrollBars = ScrollBars.Vertical;
        txtOkunacak.Font = new Font("Segoe UI", 10F);
        txtOkunacak.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtOkunacak.Text = "Hello, this is the YMH219 object oriented programming homework. "
            + "This application reads the text out loud and converts speech to text.";

        lblSes.Text = "Ses:";
        lblSes.Location = new Point(16, 134);
        lblSes.Size = new Size(36, 26);
        lblSes.TextAlign = ContentAlignment.MiddleLeft;

        cmbSesler.Location = new Point(56, 132);
        cmbSesler.Size = new Size(300, 25);
        cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;

        lblHiz.Text = "Hız:";
        lblHiz.Location = new Point(376, 134);
        lblHiz.Size = new Size(34, 26);
        lblHiz.TextAlign = ContentAlignment.MiddleLeft;

        trkHiz.Location = new Point(412, 128);
        trkHiz.Size = new Size(240, 45);
        trkHiz.Minimum = -10;
        trkHiz.Maximum = 10;
        trkHiz.Value = 0;
        trkHiz.TickFrequency = 2;

        lblHizDeger.Text = "0 (normal)";
        lblHizDeger.Location = new Point(658, 134);
        lblHizDeger.Size = new Size(120, 26);
        lblHizDeger.TextAlign = ContentAlignment.MiddleLeft;

        btnOku.Text = "Okumaya Başla";
        btnOku.Location = new Point(16, 182);
        btnOku.Size = new Size(140, 34);
        btnOku.BackColor = Color.FromArgb(214, 240, 219);
        btnOku.FlatStyle = FlatStyle.System;

        btnDuraklat.Text = "Duraklat";
        btnDuraklat.Location = new Point(164, 182);
        btnDuraklat.Size = new Size(130, 34);
        btnDuraklat.FlatStyle = FlatStyle.System;

        btnDurdur.Text = "Durdur";
        btnDurdur.Location = new Point(302, 182);
        btnDurdur.Size = new Size(120, 34);
        btnDurdur.BackColor = Color.FromArgb(250, 224, 224);
        btnDurdur.FlatStyle = FlatStyle.System;

        btnTemizle.Text = "Metni Temizle";
        btnTemizle.Location = new Point(430, 182);
        btnTemizle.Size = new Size(130, 34);
        btnTemizle.FlatStyle = FlatStyle.System;

        grpOkuma.Controls.Add(txtOkunacak);
        grpOkuma.Controls.Add(lblSes);
        grpOkuma.Controls.Add(cmbSesler);
        grpOkuma.Controls.Add(lblHiz);
        grpOkuma.Controls.Add(trkHiz);
        grpOkuma.Controls.Add(lblHizDeger);
        grpOkuma.Controls.Add(btnOku);
        grpOkuma.Controls.Add(btnDuraklat);
        grpOkuma.Controls.Add(btnDurdur);
        grpOkuma.Controls.Add(btnTemizle);

        // ---------- Konuşma tanıma grubu ----------
        grpTanima.Text = "2) Konuşma Tanıma (Speech-To-Text)";
        grpTanima.Dock = DockStyle.Fill;
        grpTanima.Padding = new Padding(12, 6, 12, 12);

        btnDinlemeyiBaslat.Text = "Dinlemeyi Başlat";
        btnDinlemeyiBaslat.Location = new Point(16, 28);
        btnDinlemeyiBaslat.Size = new Size(150, 34);
        btnDinlemeyiBaslat.BackColor = Color.FromArgb(214, 240, 219);
        btnDinlemeyiBaslat.FlatStyle = FlatStyle.System;

        btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
        btnDinlemeyiDurdur.Location = new Point(174, 28);
        btnDinlemeyiDurdur.Size = new Size(150, 34);
        btnDinlemeyiDurdur.BackColor = Color.FromArgb(250, 224, 224);
        btnDinlemeyiDurdur.FlatStyle = FlatStyle.System;

        lblTanimlayiciBilgi.Text = "Tanıyıcı denetleniyor...";
        lblTanimlayiciBilgi.Location = new Point(336, 28);
        lblTanimlayiciBilgi.Size = new Size(532, 34);
        lblTanimlayiciBilgi.TextAlign = ContentAlignment.MiddleLeft;
        lblTanimlayiciBilgi.ForeColor = Color.FromArgb(120, 70, 0);
        lblTanimlayiciBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        txtTaninan.Location = new Point(16, 72);
        txtTaninan.Size = new Size(852, 70);
        txtTaninan.Multiline = true;
        txtTaninan.ScrollBars = ScrollBars.Vertical;
        txtTaninan.ReadOnly = true;
        txtTaninan.BackColor = Color.White;
        txtTaninan.Font = new Font("Segoe UI", 10F);
        txtTaninan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        lblGecmis.Text = "Tanıma geçmişi (zaman damgası ve güven skoru ile):";
        lblGecmis.Location = new Point(16, 150);
        lblGecmis.Size = new Size(400, 22);

        lstTanimaGecmisi.Location = new Point(16, 174);
        lstTanimaGecmisi.Size = new Size(852, 74);
        lstTanimaGecmisi.Font = new Font("Consolas", 9.75F);
        lstTanimaGecmisi.IntegralHeight = false;
        lstTanimaGecmisi.HorizontalScrollbar = true;
        lstTanimaGecmisi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        btnTaninaniOku = new Button
        {
            Text = "Tanınanı Seslendir",
            Location = new Point(16, 258),
            Size = new Size(160, 32),
            FlatStyle = FlatStyle.System,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };

        btnTaninaniKaydet.Text = ".txt Olarak Kaydet";
        btnTaninaniKaydet.Location = new Point(184, 258);
        btnTaninaniKaydet.Size = new Size(160, 32);
        btnTaninaniKaydet.FlatStyle = FlatStyle.System;
        btnTaninaniKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        btnTaninaniTemizle.Text = "Geçmişi Temizle";
        btnTaninaniTemizle.Location = new Point(352, 258);
        btnTaninaniTemizle.Size = new Size(150, 32);
        btnTaninaniTemizle.FlatStyle = FlatStyle.System;
        btnTaninaniTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        grpTanima.Controls.Add(btnDinlemeyiBaslat);
        grpTanima.Controls.Add(btnDinlemeyiDurdur);
        grpTanima.Controls.Add(lblTanimlayiciBilgi);
        grpTanima.Controls.Add(txtTaninan);
        grpTanima.Controls.Add(lblGecmis);
        grpTanima.Controls.Add(lstTanimaGecmisi);
        grpTanima.Controls.Add(btnTaninaniOku);
        grpTanima.Controls.Add(btnTaninaniKaydet);
        grpTanima.Controls.Add(btnTaninaniTemizle);

        // ---------- Durum şeridi ----------
        durumEtiketi.Text = "Hazır.";
        durumEtiketi.Spring = true;
        durumEtiketi.TextAlign = ContentAlignment.MiddleLeft;
        durumSeridi.Items.Add(durumEtiketi);

        // ---------- Form ----------
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 680);
        MinimumSize = new Size(880, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Metin Okuma ve Konuşma Tanıma";
        Controls.Add(grpTanima);
        Controls.Add(grpOkuma);
        Controls.Add(durumPanel);
        Controls.Add(durumSeridi);

        ((System.ComponentModel.ISupportInitialize)trkHiz).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
