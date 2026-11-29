namespace SpeechApp;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;

    // --- Durum göstergesi ---
    private Panel durumPanel = null!;
    private Label lblIslemDurumu = null!;
    private StatusStrip durumSeridi = null!;
    private ToolStripStatusLabel durumEtiketi = null!;

    // --- Metin okuma (TTS) ---
    private GroupBox grpOkuma = null!;
    private Panel okumaDugmePanel = null!;
    private Panel okumaAyarPanel = null!;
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
    private Panel tanimaUstPanel = null!;
    private Panel tanimaAltPanel = null!;
    private Button btnDinlemeyiBaslat = null!;
    private Button btnDinlemeyiDurdur = null!;
    private Label lblTanimlayiciBilgi = null!;
    private TextBox txtTaninan = null!;
    private Label lblGecmis = null!;
    private ListBox lstTanimaGecmisi = null!;
    private Button btnTaninaniOku = null!;
    private Button btnTaninaniKaydet = null!;
    private Button btnTaninaniTemizle = null!;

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
        durumPanel = new Panel();
        lblIslemDurumu = new Label();
        durumSeridi = new StatusStrip();
        durumEtiketi = new ToolStripStatusLabel();
        grpOkuma = new GroupBox();
        okumaDugmePanel = new Panel();
        okumaAyarPanel = new Panel();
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
        tanimaUstPanel = new Panel();
        tanimaAltPanel = new Panel();
        btnDinlemeyiBaslat = new Button();
        btnDinlemeyiDurdur = new Button();
        lblTanimlayiciBilgi = new Label();
        txtTaninan = new TextBox();
        lblGecmis = new Label();
        lstTanimaGecmisi = new ListBox();
        btnTaninaniOku = new Button();
        btnTaninaniKaydet = new Button();
        btnTaninaniTemizle = new Button();

        ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
        SuspendLayout();

        // ---------- Durum göstergesi ----------
        lblIslemDurumu.Text = "HAZIR";
        lblIslemDurumu.Dock = DockStyle.Fill;
        lblIslemDurumu.TextAlign = ContentAlignment.MiddleCenter;
        lblIslemDurumu.BackColor = Color.Gainsboro;
        lblIslemDurumu.ForeColor = Color.FromArgb(70, 70, 70);
        lblIslemDurumu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblIslemDurumu.BorderStyle = BorderStyle.FixedSingle;

        durumPanel.Dock = DockStyle.Top;
        durumPanel.Height = 54;
        durumPanel.Padding = new Padding(14, 10, 14, 10);
        durumPanel.BackColor = Color.FromArgb(240, 242, 245);
        durumPanel.Controls.Add(lblIslemDurumu);

        // ---------- Metin okuma ----------
        txtOkunacak.Dock = DockStyle.Fill;
        txtOkunacak.Multiline = true;
        txtOkunacak.ScrollBars = ScrollBars.Vertical;
        txtOkunacak.Font = new Font("Segoe UI", 10F);
        txtOkunacak.Text = "Hello, this is the YMH219 object oriented programming homework. "
            + "This application reads the text out loud and converts speech to text.";

        lblSes.Text = "Ses:";
        lblSes.Location = new Point(2, 10);
        lblSes.Size = new Size(36, 26);
        lblSes.TextAlign = ContentAlignment.MiddleLeft;

        cmbSesler.Location = new Point(42, 8);
        cmbSesler.Size = new Size(250, 25);
        cmbSesler.DropDownStyle = ComboBoxStyle.DropDownList;

        lblHiz.Text = "Hız:";
        lblHiz.Location = new Point(312, 10);
        lblHiz.Size = new Size(34, 26);
        lblHiz.TextAlign = ContentAlignment.MiddleLeft;

        trkHiz.Location = new Point(348, 4);
        trkHiz.Size = new Size(220, 45);
        trkHiz.Minimum = -10;
        trkHiz.Maximum = 10;
        trkHiz.Value = 0;
        trkHiz.TickFrequency = 2;

        lblHizDeger.Text = "0 (normal)";
        lblHizDeger.Location = new Point(574, 10);
        lblHizDeger.Size = new Size(130, 26);
        lblHizDeger.TextAlign = ContentAlignment.MiddleLeft;

        okumaAyarPanel.Dock = DockStyle.Bottom;
        okumaAyarPanel.Height = 52;
        okumaAyarPanel.Controls.Add(lblSes);
        okumaAyarPanel.Controls.Add(cmbSesler);
        okumaAyarPanel.Controls.Add(lblHiz);
        okumaAyarPanel.Controls.Add(trkHiz);
        okumaAyarPanel.Controls.Add(lblHizDeger);

        btnOku.Text = "Okumaya Başla";
        btnOku.Location = new Point(2, 4);
        btnOku.Size = new Size(140, 34);
        btnOku.BackColor = Color.FromArgb(214, 240, 219);
        btnOku.FlatStyle = FlatStyle.System;

        btnDuraklat.Text = "Duraklat";
        btnDuraklat.Location = new Point(150, 4);
        btnDuraklat.Size = new Size(130, 34);
        btnDuraklat.FlatStyle = FlatStyle.System;

        btnDurdur.Text = "Durdur";
        btnDurdur.Location = new Point(288, 4);
        btnDurdur.Size = new Size(120, 34);
        btnDurdur.BackColor = Color.FromArgb(250, 224, 224);
        btnDurdur.FlatStyle = FlatStyle.System;

        btnTemizle.Text = "Metni Temizle";
        btnTemizle.Location = new Point(416, 4);
        btnTemizle.Size = new Size(130, 34);
        btnTemizle.FlatStyle = FlatStyle.System;

        okumaDugmePanel.Dock = DockStyle.Bottom;
        okumaDugmePanel.Height = 44;
        okumaDugmePanel.Controls.Add(btnOku);
        okumaDugmePanel.Controls.Add(btnDuraklat);
        okumaDugmePanel.Controls.Add(btnDurdur);
        okumaDugmePanel.Controls.Add(btnTemizle);

        grpOkuma.Text = "1) Metin Okuma (Text-To-Speech)";
        grpOkuma.Dock = DockStyle.Top;
        grpOkuma.Height = 236;
        grpOkuma.Padding = new Padding(14, 8, 14, 10);
        grpOkuma.Controls.Add(txtOkunacak);
        grpOkuma.Controls.Add(okumaAyarPanel);
        grpOkuma.Controls.Add(okumaDugmePanel);

        // ---------- Konuşma tanıma ----------
        btnDinlemeyiBaslat.Text = "Dinlemeyi Başlat";
        btnDinlemeyiBaslat.Location = new Point(2, 4);
        btnDinlemeyiBaslat.Size = new Size(150, 34);
        btnDinlemeyiBaslat.BackColor = Color.FromArgb(214, 240, 219);
        btnDinlemeyiBaslat.FlatStyle = FlatStyle.System;

        btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
        btnDinlemeyiDurdur.Location = new Point(160, 4);
        btnDinlemeyiDurdur.Size = new Size(150, 34);
        btnDinlemeyiDurdur.BackColor = Color.FromArgb(250, 224, 224);
        btnDinlemeyiDurdur.FlatStyle = FlatStyle.System;

        lblTanimlayiciBilgi.Text = "Tanıyıcı denetleniyor...";
        lblTanimlayiciBilgi.Location = new Point(320, 4);
        lblTanimlayiciBilgi.Size = new Size(420, 34);
        lblTanimlayiciBilgi.TextAlign = ContentAlignment.MiddleLeft;
        lblTanimlayiciBilgi.ForeColor = Color.FromArgb(120, 70, 0);

        tanimaUstPanel.Dock = DockStyle.Top;
        tanimaUstPanel.Height = 44;
        tanimaUstPanel.Controls.Add(btnDinlemeyiBaslat);
        tanimaUstPanel.Controls.Add(btnDinlemeyiDurdur);
        tanimaUstPanel.Controls.Add(lblTanimlayiciBilgi);

        txtTaninan.Dock = DockStyle.Top;
        txtTaninan.Height = 70;
        txtTaninan.Multiline = true;
        txtTaninan.ScrollBars = ScrollBars.Vertical;
        txtTaninan.ReadOnly = true;
        txtTaninan.BackColor = Color.White;
        txtTaninan.Font = new Font("Segoe UI", 10F);

        lblGecmis.Text = "Tanıma geçmişi (zaman damgası ve güven skoru ile):";
        lblGecmis.Dock = DockStyle.Top;
        lblGecmis.Height = 26;
        lblGecmis.TextAlign = ContentAlignment.BottomLeft;
        lblGecmis.Padding = new Padding(0, 4, 0, 0);

        lstTanimaGecmisi.Dock = DockStyle.Fill;
        lstTanimaGecmisi.Font = new Font("Consolas", 9.75F);
        lstTanimaGecmisi.IntegralHeight = false;
        lstTanimaGecmisi.HorizontalScrollbar = true;

        btnTaninaniOku.Text = "Tanınanı Seslendir";
        btnTaninaniOku.Location = new Point(2, 6);
        btnTaninaniOku.Size = new Size(160, 32);
        btnTaninaniOku.FlatStyle = FlatStyle.System;

        btnTaninaniKaydet.Text = ".txt Olarak Kaydet";
        btnTaninaniKaydet.Location = new Point(170, 6);
        btnTaninaniKaydet.Size = new Size(160, 32);
        btnTaninaniKaydet.FlatStyle = FlatStyle.System;

        btnTaninaniTemizle.Text = "Geçmişi Temizle";
        btnTaninaniTemizle.Location = new Point(338, 6);
        btnTaninaniTemizle.Size = new Size(150, 32);
        btnTaninaniTemizle.FlatStyle = FlatStyle.System;

        tanimaAltPanel.Dock = DockStyle.Bottom;
        tanimaAltPanel.Height = 44;
        tanimaAltPanel.Controls.Add(btnTaninaniOku);
        tanimaAltPanel.Controls.Add(btnTaninaniKaydet);
        tanimaAltPanel.Controls.Add(btnTaninaniTemizle);

        grpTanima.Text = "2) Konuşma Tanıma (Speech-To-Text)";
        grpTanima.Dock = DockStyle.Fill;
        grpTanima.Padding = new Padding(14, 8, 14, 10);
        grpTanima.Controls.Add(lstTanimaGecmisi);
        grpTanima.Controls.Add(lblGecmis);
        grpTanima.Controls.Add(txtTaninan);
        grpTanima.Controls.Add(tanimaUstPanel);
        grpTanima.Controls.Add(tanimaAltPanel);

        // ---------- Durum şeridi ----------
        durumEtiketi.Text = "Hazır.";
        durumEtiketi.Spring = true;
        durumEtiketi.TextAlign = ContentAlignment.MiddleLeft;
        durumSeridi.Items.Add(durumEtiketi);

        // ---------- Form ----------
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 660);
        MinimumSize = new Size(820, 620);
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
