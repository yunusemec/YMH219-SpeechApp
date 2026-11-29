using System.Text;
using SpeechApp.Modeller;
using SpeechApp.Servisler;

namespace SpeechApp;

/// <summary>
/// Uygulamanın ana penceresi. Konuşma işleri <see cref="MetinOkuyucu"/> ve
/// <see cref="KonusmaTanimlayici"/> servislerindedir; bu form yalnızca arayüzü yönetir.
/// </summary>
public partial class AnaForm : Form
{
    private readonly MetinOkuyucu _okuyucu = new();
    private readonly KonusmaTanimlayici _tanimlayici = new();

    public AnaForm()
    {
        InitializeComponent();
        OlaylariBagla();
        SesleriYukle();
        TanimlayiciDurumunuDenetle();
        DurumuYansit();
    }

    private void OlaylariBagla()
    {
        btnOku.Click += BtnOku_Click;
        btnDuraklat.Click += BtnDuraklat_Click;
        btnDurdur.Click += BtnDurdur_Click;
        btnTemizle.Click += BtnTemizle_Click;
        cmbSesler.SelectedIndexChanged += CmbSesler_SelectedIndexChanged;
        trkHiz.Scroll += TrkHiz_Scroll;

        btnDinlemeyiBaslat.Click += BtnDinlemeyiBaslat_Click;
        btnDinlemeyiDurdur.Click += BtnDinlemeyiDurdur_Click;
        btnTaninaniOku.Click += BtnTaninaniOku_Click;
        btnTaninaniKaydet.Click += BtnTaninaniKaydet_Click;
        btnTaninaniTemizle.Click += BtnTaninaniTemizle_Click;

        _okuyucu.DurumDegisti += (_, _) => GuvenliCalistir(DurumuYansit);
        _okuyucu.OkumaBitti += Okuyucu_OkumaBitti;

        _tanimlayici.SonucHazir += Tanimlayici_SonucHazir;
        _tanimlayici.Anlasilamadi += Tanimlayici_Anlasilamadi;
        _tanimlayici.DurumDegisti += (_, _) => GuvenliCalistir(DurumuYansit);
    }

    // ----------------------- Kurulum -----------------------

    /// <summary>Yüklü sesleri açılır listeye doldurur.</summary>
    private void SesleriYukle()
    {
        cmbSesler.Items.Clear();

        if (_okuyucu.SesYok)
        {
            cmbSesler.Items.Add("(yüklü ses bulunamadı)");
            cmbSesler.SelectedIndex = 0;
            cmbSesler.Enabled = false;
            btnOku.Enabled = false;
            DurumYaz("Sistemde yüklü konuşma sesi bulunamadı. Metin okuma kullanılamaz.");
            return;
        }

        foreach (string ses in _okuyucu.KullanilabilirSesler)
        {
            cmbSesler.Items.Add(ses);
        }

        cmbSesler.SelectedIndex = 0;
    }

    /// <summary>Konuşma tanıyıcının kurulu olup olmadığını denetler ve bilgilendirir.</summary>
    private void TanimlayiciDurumunuDenetle()
    {
        IReadOnlyList<string> tanimlayicilar = KonusmaTanimlayici.YukluTanimlayicilar();

        if (tanimlayicilar.Count == 0)
        {
            lblTanimlayiciBilgi.Text = "Yüklü konuşma tanıyıcı yok — konuşma tanıma kullanılamaz.";
            lblTanimlayiciBilgi.ForeColor = Color.FromArgb(183, 28, 28);
            btnDinlemeyiBaslat.Enabled = false;
            return;
        }

        lblTanimlayiciBilgi.Text = $"Yüklü tanıyıcı: {string.Join(" | ", tanimlayicilar)}";
        lblTanimlayiciBilgi.ForeColor = Color.FromArgb(120, 70, 0);
    }

    // ----------------------- Metin okuma -----------------------

    private void BtnOku_Click(object? sender, EventArgs e)
    {
        string metin = txtOkunacak.Text.Trim();
        if (metin.Length == 0)
        {
            Uyar("Önce okunacak bir metin yazın.");
            txtOkunacak.Focus();
            return;
        }

        try
        {
            if (cmbSesler.SelectedItem is string sesAdi && !_okuyucu.SesSec(sesAdi))
            {
                DurumYaz($"'{sesAdi}' sesi seçilemedi, varsayılan ses kullanılıyor.");
            }

            _okuyucu.HiziAyarla(trkHiz.Value);
            _okuyucu.Oku(metin);
            DurumYaz("Metin okunuyor...");
        }
        catch (ArgumentException hata)
        {
            HataGoster("Okunacak metin geçersiz.", hata);
        }
        catch (InvalidOperationException hata)
        {
            HataGoster("Ses aygıtı kullanılamıyor. Hoparlör/ses sürücüsü bağlı mı kontrol edin.", hata);
        }
        catch (Exception hata)
        {
            HataGoster("Metin okunurken beklenmeyen bir hata oluştu.", hata);
        }
    }

    private void BtnDuraklat_Click(object? sender, EventArgs e)
    {
        if (_okuyucu.Durum == OkumaDurumu.Okunuyor)
        {
            _okuyucu.Duraklat();
            DurumYaz("Okuma duraklatıldı.");
        }
        else if (_okuyucu.Durum == OkumaDurumu.Duraklatildi)
        {
            _okuyucu.Devam();
            DurumYaz("Okumaya devam ediliyor.");
        }
    }

    private void BtnDurdur_Click(object? sender, EventArgs e)
    {
        _okuyucu.Durdur();
        DurumYaz("Okuma durduruldu.");
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        _okuyucu.Durdur();
        txtOkunacak.Clear();
        txtOkunacak.Focus();
        DurumYaz("Metin temizlendi.");
    }

    private void CmbSesler_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbSesler.SelectedItem is string sesAdi && _okuyucu.SesSec(sesAdi))
        {
            DurumYaz($"Seçilen ses: {sesAdi}");
        }
    }

    private void TrkHiz_Scroll(object? sender, EventArgs e)
    {
        _okuyucu.HiziAyarla(trkHiz.Value);
        lblHizDeger.Text = trkHiz.Value switch
        {
            0 => "0 (normal)",
            < 0 => $"{trkHiz.Value} (yavaş)",
            _ => $"+{trkHiz.Value} (hızlı)"
        };
    }

    private void Okuyucu_OkumaBitti(object? sender, string aciklama)
    {
        GuvenliCalistir(() =>
        {
            DurumYaz(aciklama);
            DurumuYansit();
        });
    }

    // ----------------------- Konuşma tanıma -----------------------

    private void BtnDinlemeyiBaslat_Click(object? sender, EventArgs e)
    {
        try
        {
            _tanimlayici.Baslat();
            DurumYaz($"Dinleniyor... (tanıyıcı dili: {_tanimlayici.TanimlayiciDili})");
        }
        catch (InvalidOperationException hata)
        {
            HataGoster(
                "Dinleme başlatılamadı. Bilgisayarda mikrofon bulunamadı veya konuşma tanıyıcı kullanılamıyor.",
                hata);
        }
        catch (Exception hata)
        {
            HataGoster("Dinleme başlatılırken beklenmeyen bir hata oluştu.", hata);
        }
    }

    private void BtnDinlemeyiDurdur_Click(object? sender, EventArgs e)
    {
        _tanimlayici.Durdur();
        DurumYaz("Dinleme durduruldu.");
    }

    private void Tanimlayici_SonucHazir(object? sender, TanimaSonucu sonuc)
    {
        GuvenliCalistir(() =>
        {
            txtTaninan.AppendText(txtTaninan.TextLength == 0 ? sonuc.Metin : " " + sonuc.Metin);
            lstTanimaGecmisi.Items.Add(sonuc);
            lstTanimaGecmisi.TopIndex = lstTanimaGecmisi.Items.Count - 1;
            DurumYaz($"Tanındı (güven {sonuc.GuvenMetni}): {sonuc.Metin}");
        });
    }

    private void Tanimlayici_Anlasilamadi(object? sender, EventArgs e)
    {
        GuvenliCalistir(() => DurumYaz("Söylenen anlaşılamadı, lütfen tekrar deneyin."));
    }

    /// <summary>Tanınan metni sesli okur (iki servisi birlikte kullanır).</summary>
    private void BtnTaninaniOku_Click(object? sender, EventArgs e)
    {
        string metin = txtTaninan.Text.Trim();
        if (metin.Length == 0)
        {
            Uyar("Önce konuşma tanıma ile bir metin elde edin.");
            return;
        }

        txtOkunacak.Text = metin;
        BtnOku_Click(sender, e);
    }

    private void BtnTaninaniTemizle_Click(object? sender, EventArgs e)
    {
        txtTaninan.Clear();
        lstTanimaGecmisi.Items.Clear();
        DurumYaz("Tanıma geçmişi temizlendi.");
    }

    /// <summary>Tanınan metni ve geçmişi .txt dosyasına yazar.</summary>
    private void BtnTaninaniKaydet_Click(object? sender, EventArgs e)
    {
        if (lstTanimaGecmisi.Items.Count == 0 && txtTaninan.TextLength == 0)
        {
            Uyar("Kaydedilecek bir metin yok.");
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Title = "Tanınan metni kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*",
            FileName = $"taninan-metin-{DateTime.Now:yyyyMMdd-HHmmss}.txt",
            AddExtension = true,
            DefaultExt = "txt",
            OverwritePrompt = true
        };

        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var yazi = new StringBuilder();
            yazi.AppendLine("YMH219 - Konuşma Tanıma Sonuçları");
            yazi.AppendLine($"Tanıyıcı  : {(_tanimlayici.TanimlayiciAdi.Length == 0 ? "-" : _tanimlayici.TanimlayiciAdi)}");
            yazi.AppendLine($"Oluşturma : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            yazi.AppendLine(new string('-', 60));
            yazi.AppendLine("Birleştirilmiş metin:");
            yazi.AppendLine(txtTaninan.Text);
            yazi.AppendLine(new string('-', 60));
            yazi.AppendLine("Tanıma geçmişi:");

            foreach (object? satir in lstTanimaGecmisi.Items)
            {
                yazi.AppendLine(satir?.ToString());
            }

            File.WriteAllText(pencere.FileName, yazi.ToString(), Encoding.UTF8);
            DurumYaz($"Dosyaya kaydedildi: {pencere.FileName}");
            MessageBox.Show(
                $"Metin kaydedildi.\n\n{pencere.FileName}",
                "Kaydetme tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (UnauthorizedAccessException hata)
        {
            HataGoster("Bu konuma yazma izniniz yok.", hata);
        }
        catch (IOException hata)
        {
            HataGoster("Dosya yazılamadı.", hata);
        }
    }

    // ----------------------- Ortak arayüz işleri -----------------------

    /// <summary>
    /// Verilen işi arayüz iş parçacığında çalıştırır.
    /// Konuşma olayları farklı bir iş parçacığından gelir.
    /// </summary>
    private void GuvenliCalistir(Action islem)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(islem);
            }
            catch (ObjectDisposedException)
            {
                // Form kapanmış olabilir.
            }

            return;
        }

        islem();
    }

    /// <summary>Aktif işlem göstergesini ve düğmelerin durumunu günceller.</summary>
    private void DurumuYansit()
    {
        if (_okuyucu.Durum == OkumaDurumu.Okunuyor)
        {
            GostergeyiAyarla("OKUNUYOR...", Color.FromArgb(21, 101, 192));
        }
        else if (_okuyucu.Durum == OkumaDurumu.Duraklatildi)
        {
            GostergeyiAyarla("DURAKLATILDI", Color.FromArgb(191, 134, 0));
        }
        else if (_tanimlayici.Dinliyor)
        {
            GostergeyiAyarla("DİNLENİYOR...", Color.FromArgb(46, 160, 67));
        }
        else
        {
            lblIslemDurumu.Text = "HAZIR";
            lblIslemDurumu.BackColor = Color.Gainsboro;
            lblIslemDurumu.ForeColor = Color.FromArgb(70, 70, 70);
        }

        btnDuraklat.Text = _okuyucu.Durum == OkumaDurumu.Duraklatildi ? "Devam Et" : "Duraklat";
        btnDuraklat.Enabled = _okuyucu.Durum != OkumaDurumu.Hazir;
        btnDurdur.Enabled = _okuyucu.Durum != OkumaDurumu.Hazir;

        btnDinlemeyiBaslat.Enabled = !_tanimlayici.Dinliyor && KonusmaTanimlayici.TanimlayiciVarMi();
        btnDinlemeyiDurdur.Enabled = _tanimlayici.Dinliyor;
    }

    private void GostergeyiAyarla(string metin, Color renk)
    {
        lblIslemDurumu.Text = metin;
        lblIslemDurumu.BackColor = renk;
        lblIslemDurumu.ForeColor = Color.White;
    }

    private void DurumYaz(string metin)
    {
        durumEtiketi.Text = metin;
    }

    private void Uyar(string metin)
    {
        MessageBox.Show(metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void HataGoster(string mesaj, Exception hata)
    {
        DurumYaz($"Hata: {mesaj}");
        MessageBox.Show(
            $"{mesaj}\n\nTeknik ayrıntı: {hata.Message}",
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }
}
