using System.Globalization;
using System.Drawing;
using TarimCore.Modeller;
using TarimCore.Modeller.Kayitlar;
using TarimCore.Modeller.Zararlilar;
using TarimCore.Servisler;

namespace TarimUI;

public partial class AnaForm : Form
{
    private static readonly CultureInfo TurkceCulture = CultureInfo.GetCultureInfo("tr-TR");
    private readonly Color[] _renkler =
    {
        Color.Gainsboro,
        Color.PaleGreen,
        Color.Khaki,
        Color.LightCoral
    };
    private Isletme _isletme;

    public AnaForm()
    {
        InitializeComponent();

        btnParselEkle.Click += btnParselEkle_Click;
        btnParselSil.Click += btnParselSil_Click;
        btnHavaEkle.Click += btnHavaEkle_Click;
        btnHavaSil.Click += btnHavaSil_Click;
        cmbSayimParsel.SelectedIndexChanged += cmbSayimParsel_SelectedIndexChanged;
        cmbSayimZararli.SelectedIndexChanged += cmbSayimZararli_SelectedIndexChanged;
        btnSayimEkle.Click += btnSayimEkle_Click;
        cmbIlacParsel.SelectedIndexChanged += cmbIlacParsel_SelectedIndexChanged;
        btnIlaclamaEkle.Click += btnIlaclamaEkle_Click;
        cmbKayitParsel.SelectedIndexChanged += cmbKayitParsel_SelectedIndexChanged;
        btnKayitSil.Click += btnKayitSil_Click;
        btnDegerlendir.Click += btnDegerlendir_Click;
        dgvKararlar.SelectionChanged += dgvKararlar_SelectionChanged;
        btnUyarilar.Click += btnUyarilar_Click;
        btnSezonRaporu.Click += btnSezonRaporu_Click;
        mnuYeni.Click += mnuYeni_Click;
        mnuOrnek.Click += mnuOrnek_Click;
        mnuAc.Click += mnuAc_Click;
        mnuKaydet.Click += mnuKaydet_Click;
        mnuCikis.Click += mnuCikis_Click;
        Shown += AnaForm_Shown;
        tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;

        OrnekVeriyiAta();
        ComboDoldur(cmbUrun, UrunFabrikasi.UrunAdlari());
        YenileHepsi();
    }

    private void Calistir(Action islem, string basariMesaji)
    {
        try
        {
            islem();
            YenileHepsi();
            if (basariMesaji != null)
            {
                lblSonIslem.Text = basariMesaji;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Kayıt yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static string SeciliMetin(ComboBox kutu)
    {
        return Convert.ToString(kutu.SelectedItem);
    }

    private static object SeciliSatir(DataGridView tablo)
    {
        if (tablo.CurrentRow == null)
        {
            throw new InvalidOperationException("Önce listeden bir satır seçin.");
        }

        return tablo.CurrentRow.Tag;
    }

    private static void ComboDoldur(ComboBox kutu, List<string> ogeler)
    {
        string oncekiSecim = Convert.ToString(kutu.SelectedItem);
        kutu.BeginUpdate();
        try
        {
            kutu.Items.Clear();
            kutu.Items.AddRange(ogeler.ToArray());
        }
        finally
        {
            kutu.EndUpdate();
        }

        int oncekiIndeks = kutu.Items.IndexOf(oncekiSecim);
        if (oncekiIndeks >= 0)
        {
            kutu.SelectedIndex = oncekiIndeks;
        }
        else if (kutu.Items.Count > 0)
        {
            kutu.SelectedIndex = 0;
        }
        else
        {
            kutu.SelectedIndex = -1;
        }
    }

    private void YenileHepsi()
    {
        dgvParseller.Rows.Clear();
        foreach (Parsel parsel in _isletme.Parseller())
        {
            int satir = dgvParseller.Rows.Add(
                parsel.Ad,
                parsel.UrunAdi,
                parsel.AlanDekar.ToString("N1", TurkceCulture),
                string.Join(", ", parsel.ZararliAdlari()),
                parsel.ToplamMaliyet().ToString("N2", TurkceCulture));
            dgvParseller.Rows[satir].Tag = parsel;
        }
        dgvParseller.ClearSelection();
        dgvParseller.CurrentCell = null;

        dgvHava.Rows.Clear();
        foreach (HavaKaydi kayit in _isletme.HavaKayitlari())
        {
            int satir = dgvHava.Rows.Add(
                kayit.Tarih.ToString("dd.MM.yyyy"),
                kayit.EnDusukSicaklik.ToString("N1", TurkceCulture),
                kayit.EnYuksekSicaklik.ToString("N1", TurkceCulture),
                kayit.OrtalamaSicaklik.ToString("N1", TurkceCulture),
                kayit.AksamSicakligi.ToString("N1", TurkceCulture),
                kayit.IslaklikSuresiSaat.ToString("N1", TurkceCulture));
            dgvHava.Rows[satir].Tag = kayit;
        }
        dgvHava.ClearSelection();
        dgvHava.CurrentCell = null;

        List<string> parselAdlari = _isletme.ParselAdlari();
        ComboDoldur(cmbSayimParsel, parselAdlari);
        ComboDoldur(cmbIlacParsel, parselAdlari);
        ComboDoldur(cmbKayitParsel, parselAdlari);
        ComboDoldur(cmbDegParsel, parselAdlari);

        SayimParselSeciminiYenile();
        IlaclamaParselSeciminiYenile();
        KayitlariYenile();

        lblDurum.Text =
            $"{_isletme.Ad} | {_isletme.ParselSayisi} parsel | {_isletme.HavaKayitlari().Count} günlük hava kaydı | " +
            $"Toplam ilaçlama maliyeti: {_isletme.ToplamMaliyet().ToString("N2", TurkceCulture)} TL";
        Text = $"İlaçlamalı mıyım? — {_isletme.Ad}";
    }

    // Tablo ilk göründüğünde Windows ilk satırı kendiliğinden seçer; tıklanmadan silme olmasın diye seçimi kaldırır.
    private void TabloSecimleriniTemizle()
    {
        dgvParseller.ClearSelection();
        dgvParseller.CurrentCell = null;
        dgvHava.ClearSelection();
        dgvHava.CurrentCell = null;
        dgvKayitlar.ClearSelection();
        dgvKayitlar.CurrentCell = null;
    }

    // İşletme değişince önceki işletmeye ait karar, uyarı ve rapor ekranda kalmasın.
    private void SonuclariTemizle()
    {
        dgvKararlar.Rows.Clear();
        txtKararDetay.Clear();
        lstUyarilar.Items.Clear();
        txtRapor.Clear();
    }

    private void AnaForm_Shown(object sender, EventArgs e)
    {
        TabloSecimleriniTemizle();
    }

    private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        TabloSecimleriniTemizle();
    }

    private void SayimParselSeciminiYenile()
    {
        string parselAdi = SeciliMetin(cmbSayimParsel);
        List<string> zararliAdlari = string.IsNullOrEmpty(parselAdi)
            ? new List<string>()
            : _isletme.ParselGetir(parselAdi).SayimYapilabilirZararliAdlari();

        ComboDoldur(cmbSayimZararli, zararliAdlari);
        SayimZararliSeciminiYenile();
    }

    private void SayimZararliSeciminiYenile()
    {
        string parselAdi = SeciliMetin(cmbSayimParsel);
        string zararliAdi = SeciliMetin(cmbSayimZararli);
        if (string.IsNullOrEmpty(parselAdi) || string.IsNullOrEmpty(zararliAdi))
        {
            lblTalimat.Text =
                "Bu parselde sayımla izlenen zararlı yoksa liste boş kalır (elma ve bağ zararlıları sayımla değil, hava kayıtlarıyla izlenir).";
            lblIncelenen.Text = "İncelenen:";
            lblBulunan.Text = "Bulunan:";
            lblBirim.Text = "Sonuç bu birimle değerlendirilir: ";
            return;
        }

        ZararliEtmen zararli = _isletme.ParselGetir(parselAdi).ZararliGetir(zararliAdi);
        lblTalimat.Text = zararli.TakipTalimati;
        lblIncelenen.Text = zararli.IncelenenEtiketi + ":";
        lblBulunan.Text = zararli.BulunanEtiketi + ":";
        lblBirim.Text = "Sonuç bu birimle değerlendirilir: " + zararli.OlcuBirimi;
    }

    private void IlaclamaParselSeciminiYenile()
    {
        string parselAdi = SeciliMetin(cmbIlacParsel);
        if (string.IsNullOrEmpty(parselAdi))
        {
            ComboDoldur(cmbIlacHedef, new List<string>());
            nudIlacAlan.Value = nudIlacAlan.Minimum;
            return;
        }

        Parsel parsel = _isletme.ParselGetir(parselAdi);
        ComboDoldur(cmbIlacHedef, parsel.ZararliAdlari());
        nudIlacAlan.Value = (decimal)parsel.AlanDekar;
    }

    private void KayitlariYenile()
    {
        dgvKayitlar.Rows.Clear();
        string parselAdi = SeciliMetin(cmbKayitParsel);
        if (!string.IsNullOrEmpty(parselAdi))
        {
            foreach (Kayit kayit in _isletme.ParselGetir(parselAdi).Kayitlar())
            {
                int satir = dgvKayitlar.Rows.Add(
                    kayit.Tarih.ToString("dd.MM.yyyy"),
                    kayit.KayitTuru,
                    kayit.Ozet());
                dgvKayitlar.Rows[satir].Tag = kayit;
            }
        }

        dgvKayitlar.ClearSelection();
        dgvKayitlar.CurrentCell = null;
    }

    private void btnParselEkle_Click(object sender, EventArgs e)
    {
        Calistir(() => _isletme.ParselEkle(txtParselAd.Text, SeciliMetin(cmbUrun), (double)nudAlan.Value),
                 "Parsel eklendi.");
    }

    private void btnParselSil_Click(object sender, EventArgs e)
    {
        try
        {
            Parsel parsel = (Parsel)SeciliSatir(dgvParseller);
            DialogResult onay = MessageBox.Show(
                $"'{parsel.Ad}' parselini silmek istiyor musunuz?",
                "Parsel silme onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                Calistir(() => _isletme.ParselSil(parsel.Ad), "Parsel silindi.");
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Kayıt yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnHavaEkle_Click(object sender, EventArgs e)
    {
        Calistir(() => _isletme.HavaKaydiEkle(
                     dtpHavaTarih.Value.Date,
                     (double)nudMin.Value,
                     (double)nudMax.Value,
                     (double)nudAksam.Value,
                     (double)nudIslaklik.Value),
                 "Hava kaydı eklendi.");
    }

    private void btnHavaSil_Click(object sender, EventArgs e)
    {
        Calistir(() =>
        {
            HavaKaydi kayit = (HavaKaydi)SeciliSatir(dgvHava);
            if (!_isletme.HavaKaydiSil(kayit.Tarih))
            {
                throw new InvalidOperationException("Seçili hava kaydı bulunamadı.");
            }
        }, "Hava kaydı silindi.");
    }

    private void cmbSayimParsel_SelectedIndexChanged(object sender, EventArgs e)
    {
        SayimParselSeciminiYenile();
    }

    private void cmbSayimZararli_SelectedIndexChanged(object sender, EventArgs e)
    {
        SayimZararliSeciminiYenile();
    }

    private void btnSayimEkle_Click(object sender, EventArgs e)
    {
        Calistir(() => _isletme.SayimEkle(
                     SeciliMetin(cmbSayimParsel),
                     SeciliMetin(cmbSayimZararli),
                     dtpSayimTarih.Value.Date,
                     (int)nudIncelenen.Value,
                     (int)nudBulunan.Value),
                 "Sayım kaydedildi.");
    }

    private void cmbIlacParsel_SelectedIndexChanged(object sender, EventArgs e)
    {
        IlaclamaParselSeciminiYenile();
    }

    private void btnIlaclamaEkle_Click(object sender, EventArgs e)
    {
        Calistir(() => _isletme.IlaclamaEkle(
                     SeciliMetin(cmbIlacParsel),
                     dtpIlacTarih.Value.Date,
                     txtIlacAdi.Text,
                     SeciliMetin(cmbIlacHedef),
                     (int)nudHasatGun.Value,
                     nudDekarMaliyet.Value,
                     (double)nudIlacAlan.Value),
                 "İlaçlama kaydedildi.");
    }

    private void cmbKayitParsel_SelectedIndexChanged(object sender, EventArgs e)
    {
        KayitlariYenile();
    }

    private void btnKayitSil_Click(object sender, EventArgs e)
    {
        Calistir(() =>
        {
            Parsel parsel = _isletme.ParselGetir(SeciliMetin(cmbKayitParsel));
            Kayit kayit = (Kayit)SeciliSatir(dgvKayitlar);
            if (!parsel.KayitSil(kayit))
            {
                throw new InvalidOperationException("Seçili kayıt bulunamadı.");
            }
        }, "Kayıt silindi.");
    }

    private void DegerlendirmeGoster()
    {
        dgvKararlar.Rows.Clear();
        txtKararDetay.Clear();

        foreach (MucadeleKarari karar in _isletme.Degerlendir(
                     SeciliMetin(cmbDegParsel),
                     dtpDegTarih.Value.Date))
        {
            int satir = dgvKararlar.Rows.Add(
                karar.ZararliAdi,
                karar.YontemAdi,
                karar.DurumMetni,
                karar.OlculenDeger.ToString("0.##", TurkceCulture),
                karar.EsikDegeri.ToString("0.##", TurkceCulture),
                karar.OlcuBirimi);
            DataGridViewRow satirNesnesi = dgvKararlar.Rows[satir];
            satirNesnesi.Tag = karar;
            satirNesnesi.DefaultCellStyle.BackColor = _renkler[karar.OnemDerecesi];
            satirNesnesi.DefaultCellStyle.SelectionBackColor = _renkler[karar.OnemDerecesi];
            satirNesnesi.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        if (dgvKararlar.Rows.Count > 0)
        {
            dgvKararlar.CurrentCell = dgvKararlar.Rows[0].Cells[0];
            dgvKararlar.Rows[0].Selected = true;
            KararDetayiniGoster();
        }
        else
        {
            dgvKararlar.ClearSelection();
            dgvKararlar.CurrentCell = null;
            txtKararDetay.Clear();
        }
    }

    private void KararDetayiniGoster()
    {
        if (dgvKararlar.SelectedRows.Count == 0 || dgvKararlar.SelectedRows[0].Tag == null)
        {
            txtKararDetay.Clear();
            return;
        }

        MucadeleKarari karar = (MucadeleKarari)dgvKararlar.SelectedRows[0].Tag;
        txtKararDetay.Text = karar.RaporOlustur();
    }

    private void btnDegerlendir_Click(object sender, EventArgs e)
    {
        Calistir(DegerlendirmeGoster, "Değerlendirme tamamlandı.");
    }

    private void dgvKararlar_SelectionChanged(object sender, EventArgs e)
    {
        KararDetayiniGoster();
    }

    private void btnUyarilar_Click(object sender, EventArgs e)
    {
        Calistir(() =>
        {
            lstUyarilar.Items.Clear();
            lstUyarilar.Items.AddRange(_isletme.UyariUret(dtpRaporTarih.Value.Date).ToArray());
        }, "Uyarılar gösterildi.");
    }

    private void btnSezonRaporu_Click(object sender, EventArgs e)
    {
        Calistir(() => txtRapor.Text = _isletme.RaporOlustur(), "Sezon raporu oluşturuldu.");
    }

    private void OrnekVeriyiAta()
    {
        _isletme = OrnekVeri.OrnekIsletmeOlustur();
        dtpDegTarih.Value = OrnekVeri.OnerilenDegerlendirmeTarihi;
        dtpRaporTarih.Value = OrnekVeri.OnerilenDegerlendirmeTarihi;
    }

    private void mnuYeni_Click(object sender, EventArgs e)
    {
        Calistir(() =>
        {
            _isletme = new Isletme("Yeni İşletme");
            SonuclariTemizle();
        }, "Yeni işletme oluşturuldu.");
    }

    private void mnuOrnek_Click(object sender, EventArgs e)
    {
        Calistir(() =>
        {
            OrnekVeriyiAta();
            SonuclariTemizle();
        }, "Örnek veri yüklendi.");
    }

    private void mnuAc_Click(object sender, EventArgs e)
    {
        using OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "İşletme dosyası (*.json)|*.json";
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            Calistir(() =>
            {
                _isletme = Isletme.Yukle(dialog.FileName);
                SonuclariTemizle();
            }, "İşletme yüklendi.");
        }
    }

    private void mnuKaydet_Click(object sender, EventArgs e)
    {
        using SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "İşletme dosyası (*.json)|*.json";
        dialog.FileName = "isletme.json";
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            Calistir(() => _isletme.Kaydet(dialog.FileName), "İşletme kaydedildi.");
        }
    }

    private void mnuCikis_Click(object sender, EventArgs e)
    {
        Close();
    }
}
