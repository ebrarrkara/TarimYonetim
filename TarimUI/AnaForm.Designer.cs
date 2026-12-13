namespace TarimUI;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuDosya;
    private ToolStripMenuItem mnuYeni;
    private ToolStripMenuItem mnuOrnek;
    private ToolStripMenuItem mnuAc;
    private ToolStripMenuItem mnuKaydet;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripMenuItem mnuCikis;
    private TabControl tabControl;
    private TabPage tabParseller;
    private TabPage tabHava;
    private TabPage tabSayim;
    private TabPage tabIlaclama;
    private TabPage tabKayitlar;
    private TabPage tabDegerlendirme;
    private TabPage tabRapor;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblSonIslem;
    private Label lblParselAd;
    private TextBox txtParselAd;
    private Label lblUrun;
    private ComboBox cmbUrun;
    private Label lblAlan;
    private NumericUpDown nudAlan;
    private Button btnParselEkle;
    private Button btnParselSil;
    private Label lblParselBilgi;
    private DataGridView dgvParseller;
    private DataGridViewTextBoxColumn colParsel;
    private DataGridViewTextBoxColumn colUrun;
    private DataGridViewTextBoxColumn colAlan;
    private DataGridViewTextBoxColumn colZararlilar;
    private DataGridViewTextBoxColumn colMaliyet;
    private Label lblHavaTarih;
    private DateTimePicker dtpHavaTarih;
    private Label lblMin;
    private NumericUpDown nudMin;
    private Label lblMax;
    private NumericUpDown nudMax;
    private Label lblAksam;
    private NumericUpDown nudAksam;
    private Label lblIslaklik;
    private NumericUpDown nudIslaklik;
    private Button btnHavaEkle;
    private Button btnHavaSil;
    private Label lblHavaBilgi;
    private DataGridView dgvHava;
    private DataGridViewTextBoxColumn colHavaTarih;
    private DataGridViewTextBoxColumn colHavaMin;
    private DataGridViewTextBoxColumn colHavaMax;
    private DataGridViewTextBoxColumn colHavaOrtalama;
    private DataGridViewTextBoxColumn colHavaAksam;
    private DataGridViewTextBoxColumn colHavaIslaklik;
    private Label lblSayimParsel;
    private ComboBox cmbSayimParsel;
    private Label lblSayimZararli;
    private ComboBox cmbSayimZararli;
    private Label lblSayimTarih;
    private DateTimePicker dtpSayimTarih;
    private Label lblIncelenen;
    private NumericUpDown nudIncelenen;
    private Label lblBulunan;
    private NumericUpDown nudBulunan;
    private Button btnSayimEkle;
    private Label lblTalimatBaslik;
    private Label lblTalimat;
    private Label lblBirim;
    private Label lblIlacParsel;
    private ComboBox cmbIlacParsel;
    private Label lblIlacHedef;
    private ComboBox cmbIlacHedef;
    private Label lblIlacTarih;
    private DateTimePicker dtpIlacTarih;
    private Label lblIlacAdi;
    private TextBox txtIlacAdi;
    private Label lblHasatGun;
    private NumericUpDown nudHasatGun;
    private Label lblDekarMaliyet;
    private NumericUpDown nudDekarMaliyet;
    private Label lblIlacAlan;
    private NumericUpDown nudIlacAlan;
    private Button btnIlaclamaEkle;
    private Label lblIlacBilgi;
    private Label lblKayitParsel;
    private ComboBox cmbKayitParsel;
    private Button btnKayitSil;
    private DataGridView dgvKayitlar;
    private DataGridViewTextBoxColumn colKayitTarih;
    private DataGridViewTextBoxColumn colKayitTuru;
    private DataGridViewTextBoxColumn colKayitOzet;
    private Label lblDegParsel;
    private ComboBox cmbDegParsel;
    private Label lblDegTarih;
    private DateTimePicker dtpDegTarih;
    private Button btnDegerlendir;
    private DataGridView dgvKararlar;
    private DataGridViewTextBoxColumn colKararZararli;
    private DataGridViewTextBoxColumn colKararYontem;
    private DataGridViewTextBoxColumn colKararDurum;
    private DataGridViewTextBoxColumn colKararOlculen;
    private DataGridViewTextBoxColumn colKararEsik;
    private DataGridViewTextBoxColumn colKararBirim;
    private Label lblRenkler;
    private TextBox txtKararDetay;
    private Label lblRaporTarih;
    private DateTimePicker dtpRaporTarih;
    private Button btnUyarilar;
    private Button btnSezonRaporu;
    private ListBox lstUyarilar;
    private TextBox txtRapor;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.menuStrip = new System.Windows.Forms.MenuStrip();
        this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuYeni = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuOrnek = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuAc = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuKaydet = new System.Windows.Forms.ToolStripMenuItem();
        this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        this.mnuCikis = new System.Windows.Forms.ToolStripMenuItem();
        this.tabControl = new System.Windows.Forms.TabControl();
        this.tabParseller = new System.Windows.Forms.TabPage();
        this.tabHava = new System.Windows.Forms.TabPage();
        this.tabSayim = new System.Windows.Forms.TabPage();
        this.tabIlaclama = new System.Windows.Forms.TabPage();
        this.tabKayitlar = new System.Windows.Forms.TabPage();
        this.tabDegerlendirme = new System.Windows.Forms.TabPage();
        this.tabRapor = new System.Windows.Forms.TabPage();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblSonIslem = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblParselAd = new System.Windows.Forms.Label();
        this.txtParselAd = new System.Windows.Forms.TextBox();
        this.lblUrun = new System.Windows.Forms.Label();
        this.cmbUrun = new System.Windows.Forms.ComboBox();
        this.lblAlan = new System.Windows.Forms.Label();
        this.nudAlan = new System.Windows.Forms.NumericUpDown();
        this.btnParselEkle = new System.Windows.Forms.Button();
        this.btnParselSil = new System.Windows.Forms.Button();
        this.lblParselBilgi = new System.Windows.Forms.Label();
        this.dgvParseller = new System.Windows.Forms.DataGridView();
        this.colParsel = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUrun = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colAlan = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colZararlilar = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colMaliyet = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblHavaTarih = new System.Windows.Forms.Label();
        this.dtpHavaTarih = new System.Windows.Forms.DateTimePicker();
        this.lblMin = new System.Windows.Forms.Label();
        this.nudMin = new System.Windows.Forms.NumericUpDown();
        this.lblMax = new System.Windows.Forms.Label();
        this.nudMax = new System.Windows.Forms.NumericUpDown();
        this.lblAksam = new System.Windows.Forms.Label();
        this.nudAksam = new System.Windows.Forms.NumericUpDown();
        this.lblIslaklik = new System.Windows.Forms.Label();
        this.nudIslaklik = new System.Windows.Forms.NumericUpDown();
        this.btnHavaEkle = new System.Windows.Forms.Button();
        this.btnHavaSil = new System.Windows.Forms.Button();
        this.lblHavaBilgi = new System.Windows.Forms.Label();
        this.dgvHava = new System.Windows.Forms.DataGridView();
        this.colHavaTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHavaMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHavaMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHavaOrtalama = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHavaAksam = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHavaIslaklik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblSayimParsel = new System.Windows.Forms.Label();
        this.cmbSayimParsel = new System.Windows.Forms.ComboBox();
        this.lblSayimZararli = new System.Windows.Forms.Label();
        this.cmbSayimZararli = new System.Windows.Forms.ComboBox();
        this.lblSayimTarih = new System.Windows.Forms.Label();
        this.dtpSayimTarih = new System.Windows.Forms.DateTimePicker();
        this.lblIncelenen = new System.Windows.Forms.Label();
        this.nudIncelenen = new System.Windows.Forms.NumericUpDown();
        this.lblBulunan = new System.Windows.Forms.Label();
        this.nudBulunan = new System.Windows.Forms.NumericUpDown();
        this.btnSayimEkle = new System.Windows.Forms.Button();
        this.lblTalimatBaslik = new System.Windows.Forms.Label();
        this.lblTalimat = new System.Windows.Forms.Label();
        this.lblBirim = new System.Windows.Forms.Label();
        this.lblIlacParsel = new System.Windows.Forms.Label();
        this.cmbIlacParsel = new System.Windows.Forms.ComboBox();
        this.lblIlacHedef = new System.Windows.Forms.Label();
        this.cmbIlacHedef = new System.Windows.Forms.ComboBox();
        this.lblIlacTarih = new System.Windows.Forms.Label();
        this.dtpIlacTarih = new System.Windows.Forms.DateTimePicker();
        this.lblIlacAdi = new System.Windows.Forms.Label();
        this.txtIlacAdi = new System.Windows.Forms.TextBox();
        this.lblHasatGun = new System.Windows.Forms.Label();
        this.nudHasatGun = new System.Windows.Forms.NumericUpDown();
        this.lblDekarMaliyet = new System.Windows.Forms.Label();
        this.nudDekarMaliyet = new System.Windows.Forms.NumericUpDown();
        this.lblIlacAlan = new System.Windows.Forms.Label();
        this.nudIlacAlan = new System.Windows.Forms.NumericUpDown();
        this.btnIlaclamaEkle = new System.Windows.Forms.Button();
        this.lblIlacBilgi = new System.Windows.Forms.Label();
        this.lblKayitParsel = new System.Windows.Forms.Label();
        this.cmbKayitParsel = new System.Windows.Forms.ComboBox();
        this.btnKayitSil = new System.Windows.Forms.Button();
        this.dgvKayitlar = new System.Windows.Forms.DataGridView();
        this.colKayitTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKayitTuru = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKayitOzet = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblDegParsel = new System.Windows.Forms.Label();
        this.cmbDegParsel = new System.Windows.Forms.ComboBox();
        this.lblDegTarih = new System.Windows.Forms.Label();
        this.dtpDegTarih = new System.Windows.Forms.DateTimePicker();
        this.btnDegerlendir = new System.Windows.Forms.Button();
        this.dgvKararlar = new System.Windows.Forms.DataGridView();
        this.colKararZararli = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKararYontem = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKararDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKararOlculen = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKararEsik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKararBirim = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblRenkler = new System.Windows.Forms.Label();
        this.txtKararDetay = new System.Windows.Forms.TextBox();
        this.lblRaporTarih = new System.Windows.Forms.Label();
        this.dtpRaporTarih = new System.Windows.Forms.DateTimePicker();
        this.btnUyarilar = new System.Windows.Forms.Button();
        this.btnSezonRaporu = new System.Windows.Forms.Button();
        this.lstUyarilar = new System.Windows.Forms.ListBox();
        this.txtRapor = new System.Windows.Forms.TextBox();
        ((System.ComponentModel.ISupportInitialize)(this.nudAlan)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMin)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMax)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudAksam)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudIslaklik)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvHava)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudIncelenen)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudBulunan)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudHasatGun)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudDekarMaliyet)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudIlacAlan)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKayitlar)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKararlar)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvParseller)).BeginInit();
        this.menuStrip.SuspendLayout();
        this.tabControl.SuspendLayout();
        this.tabParseller.SuspendLayout();
        this.tabHava.SuspendLayout();
        this.tabSayim.SuspendLayout();
        this.tabIlaclama.SuspendLayout();
        this.tabKayitlar.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        //
        // menuStrip
        //
        this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDosya});
        this.menuStrip.Location = new System.Drawing.Point(0, 0);
        this.menuStrip.Name = "menuStrip";
        this.menuStrip.Size = new System.Drawing.Size(1024, 24);
        this.menuStrip.TabIndex = 0;
        //
        // mnuDosya
        //
        this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuYeni,
            this.mnuOrnek,
            this.mnuAc,
            this.mnuKaydet,
            this.toolStripSeparator1,
            this.mnuCikis});
        this.mnuDosya.Name = "mnuDosya";
        this.mnuDosya.Text = "&Dosya";
        //
        // mnuYeni
        //
        this.mnuYeni.Name = "mnuYeni";
        this.mnuYeni.Text = "Yeni işletme";
        //
        // mnuOrnek
        //
        this.mnuOrnek.Name = "mnuOrnek";
        this.mnuOrnek.Text = "Örnek veriyi yükle";
        //
        // mnuAc
        //
        this.mnuAc.Name = "mnuAc";
        this.mnuAc.Text = "Aç...";
        //
        // mnuKaydet
        //
        this.mnuKaydet.Name = "mnuKaydet";
        this.mnuKaydet.Text = "Kaydet...";
        //
        // mnuCikis
        //
        this.mnuCikis.Name = "mnuCikis";
        this.mnuCikis.Text = "Çıkış";
        //
        // tabControl
        //
        this.tabControl.Controls.Add(this.tabParseller);
        this.tabControl.Controls.Add(this.tabHava);
        this.tabControl.Controls.Add(this.tabSayim);
        this.tabControl.Controls.Add(this.tabIlaclama);
        this.tabControl.Controls.Add(this.tabKayitlar);
        this.tabControl.Controls.Add(this.tabDegerlendirme);
        this.tabControl.Controls.Add(this.tabRapor);
        this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabControl.Location = new System.Drawing.Point(0, 24);
        this.tabControl.Name = "tabControl";
        this.tabControl.SelectedIndex = 0;
        this.tabControl.Size = new System.Drawing.Size(1024, 630);
        this.tabControl.TabIndex = 1;
        //
        // tabParseller
        //
        this.tabParseller.Controls.Add(this.lblParselAd);
        this.tabParseller.Controls.Add(this.txtParselAd);
        this.tabParseller.Controls.Add(this.lblUrun);
        this.tabParseller.Controls.Add(this.cmbUrun);
        this.tabParseller.Controls.Add(this.lblAlan);
        this.tabParseller.Controls.Add(this.nudAlan);
        this.tabParseller.Controls.Add(this.btnParselEkle);
        this.tabParseller.Controls.Add(this.btnParselSil);
        this.tabParseller.Controls.Add(this.lblParselBilgi);
        this.tabParseller.Controls.Add(this.dgvParseller);
        this.tabParseller.Location = new System.Drawing.Point(4, 24);
        this.tabParseller.Name = "tabParseller";
        this.tabParseller.Padding = new System.Windows.Forms.Padding(3);
        this.tabParseller.Size = new System.Drawing.Size(1016, 602);
        this.tabParseller.TabIndex = 0;
        this.tabParseller.Text = "Parseller";
        this.tabParseller.UseVisualStyleBackColor = true;
        //
        // tabHava
        //
        this.tabHava.Controls.Add(this.lblHavaTarih);
        this.tabHava.Controls.Add(this.dtpHavaTarih);
        this.tabHava.Controls.Add(this.lblMin);
        this.tabHava.Controls.Add(this.nudMin);
        this.tabHava.Controls.Add(this.lblMax);
        this.tabHava.Controls.Add(this.nudMax);
        this.tabHava.Controls.Add(this.lblAksam);
        this.tabHava.Controls.Add(this.nudAksam);
        this.tabHava.Controls.Add(this.lblIslaklik);
        this.tabHava.Controls.Add(this.nudIslaklik);
        this.tabHava.Controls.Add(this.btnHavaEkle);
        this.tabHava.Controls.Add(this.btnHavaSil);
        this.tabHava.Controls.Add(this.lblHavaBilgi);
        this.tabHava.Controls.Add(this.dgvHava);
        this.tabHava.Location = new System.Drawing.Point(4, 24);
        this.tabHava.Name = "tabHava";
        this.tabHava.Padding = new System.Windows.Forms.Padding(3);
        this.tabHava.Size = new System.Drawing.Size(1016, 602);
        this.tabHava.TabIndex = 1;
        this.tabHava.Text = "Hava Kaydı";
        this.tabHava.UseVisualStyleBackColor = true;
        //
        // tabSayim
        //
        this.tabSayim.Controls.Add(this.lblSayimParsel);
        this.tabSayim.Controls.Add(this.cmbSayimParsel);
        this.tabSayim.Controls.Add(this.lblSayimZararli);
        this.tabSayim.Controls.Add(this.cmbSayimZararli);
        this.tabSayim.Controls.Add(this.lblSayimTarih);
        this.tabSayim.Controls.Add(this.dtpSayimTarih);
        this.tabSayim.Controls.Add(this.lblIncelenen);
        this.tabSayim.Controls.Add(this.nudIncelenen);
        this.tabSayim.Controls.Add(this.lblBulunan);
        this.tabSayim.Controls.Add(this.nudBulunan);
        this.tabSayim.Controls.Add(this.btnSayimEkle);
        this.tabSayim.Controls.Add(this.lblTalimatBaslik);
        this.tabSayim.Controls.Add(this.lblTalimat);
        this.tabSayim.Controls.Add(this.lblBirim);
        this.tabSayim.Location = new System.Drawing.Point(4, 24);
        this.tabSayim.Name = "tabSayim";
        this.tabSayim.Padding = new System.Windows.Forms.Padding(3);
        this.tabSayim.Size = new System.Drawing.Size(1016, 602);
        this.tabSayim.TabIndex = 2;
        this.tabSayim.Text = "Sayım";
        this.tabSayim.UseVisualStyleBackColor = true;
        //
        // tabIlaclama
        //
        this.tabIlaclama.Controls.Add(this.lblIlacParsel);
        this.tabIlaclama.Controls.Add(this.cmbIlacParsel);
        this.tabIlaclama.Controls.Add(this.lblIlacHedef);
        this.tabIlaclama.Controls.Add(this.cmbIlacHedef);
        this.tabIlaclama.Controls.Add(this.lblIlacTarih);
        this.tabIlaclama.Controls.Add(this.dtpIlacTarih);
        this.tabIlaclama.Controls.Add(this.lblIlacAdi);
        this.tabIlaclama.Controls.Add(this.txtIlacAdi);
        this.tabIlaclama.Controls.Add(this.lblHasatGun);
        this.tabIlaclama.Controls.Add(this.nudHasatGun);
        this.tabIlaclama.Controls.Add(this.lblDekarMaliyet);
        this.tabIlaclama.Controls.Add(this.nudDekarMaliyet);
        this.tabIlaclama.Controls.Add(this.lblIlacAlan);
        this.tabIlaclama.Controls.Add(this.nudIlacAlan);
        this.tabIlaclama.Controls.Add(this.btnIlaclamaEkle);
        this.tabIlaclama.Controls.Add(this.lblIlacBilgi);
        this.tabIlaclama.Location = new System.Drawing.Point(4, 24);
        this.tabIlaclama.Name = "tabIlaclama";
        this.tabIlaclama.Padding = new System.Windows.Forms.Padding(3);
        this.tabIlaclama.Size = new System.Drawing.Size(1016, 602);
        this.tabIlaclama.TabIndex = 3;
        this.tabIlaclama.Text = "İlaçlama";
        this.tabIlaclama.UseVisualStyleBackColor = true;
        //
        // tabKayitlar
        //
        this.tabKayitlar.Controls.Add(this.lblKayitParsel);
        this.tabKayitlar.Controls.Add(this.cmbKayitParsel);
        this.tabKayitlar.Controls.Add(this.btnKayitSil);
        this.tabKayitlar.Controls.Add(this.dgvKayitlar);
        this.tabKayitlar.Location = new System.Drawing.Point(4, 24);
        this.tabKayitlar.Name = "tabKayitlar";
        this.tabKayitlar.Padding = new System.Windows.Forms.Padding(3);
        this.tabKayitlar.Size = new System.Drawing.Size(1016, 602);
        this.tabKayitlar.TabIndex = 4;
        this.tabKayitlar.Text = "Kayıtlar";
        this.tabKayitlar.UseVisualStyleBackColor = true;
        //
        // tabDegerlendirme
        //
        this.tabDegerlendirme.Controls.Add(this.lblDegParsel);
        this.tabDegerlendirme.Controls.Add(this.cmbDegParsel);
        this.tabDegerlendirme.Controls.Add(this.lblDegTarih);
        this.tabDegerlendirme.Controls.Add(this.dtpDegTarih);
        this.tabDegerlendirme.Controls.Add(this.btnDegerlendir);
        this.tabDegerlendirme.Controls.Add(this.dgvKararlar);
        this.tabDegerlendirme.Controls.Add(this.lblRenkler);
        this.tabDegerlendirme.Controls.Add(this.txtKararDetay);
        this.tabDegerlendirme.Location = new System.Drawing.Point(4, 24);
        this.tabDegerlendirme.Name = "tabDegerlendirme";
        this.tabDegerlendirme.Padding = new System.Windows.Forms.Padding(3);
        this.tabDegerlendirme.Size = new System.Drawing.Size(1016, 602);
        this.tabDegerlendirme.TabIndex = 5;
        this.tabDegerlendirme.Text = "Değerlendirme";
        this.tabDegerlendirme.UseVisualStyleBackColor = true;
        //
        // tabRapor
        //
        this.tabRapor.Controls.Add(this.lblRaporTarih);
        this.tabRapor.Controls.Add(this.dtpRaporTarih);
        this.tabRapor.Controls.Add(this.btnUyarilar);
        this.tabRapor.Controls.Add(this.btnSezonRaporu);
        this.tabRapor.Controls.Add(this.lstUyarilar);
        this.tabRapor.Controls.Add(this.txtRapor);
        this.tabRapor.Location = new System.Drawing.Point(4, 24);
        this.tabRapor.Name = "tabRapor";
        this.tabRapor.Padding = new System.Windows.Forms.Padding(3);
        this.tabRapor.Size = new System.Drawing.Size(1016, 602);
        this.tabRapor.TabIndex = 6;
        this.tabRapor.Text = "Rapor / Uyarılar";
        this.tabRapor.UseVisualStyleBackColor = true;
        //
        // statusStrip
        //
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum,
            this.lblSonIslem});
        this.statusStrip.Location = new System.Drawing.Point(0, 654);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(1024, 26);
        this.statusStrip.TabIndex = 2;
        //
        // lblDurum
        //
        this.lblDurum.Name = "lblDurum";
        this.lblDurum.Spring = true;
        this.lblDurum.Text = "Örnek Çiftlik | 5 parsel | 181 günlük hava kaydı | Toplam ilaçlama maliyeti: 1.380,00 TL";
        this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblSonIslem
        //
        this.lblSonIslem.ForeColor = System.Drawing.Color.ForestGreen;
        this.lblSonIslem.Name = "lblSonIslem";
        this.lblSonIslem.Text = "";
        //
        // lblParselAd
        //
        this.lblParselAd.AutoSize = true;
        this.lblParselAd.Location = new System.Drawing.Point(18, 22);
        this.lblParselAd.Name = "lblParselAd";
        this.lblParselAd.Size = new System.Drawing.Size(64, 15);
        this.lblParselAd.TabIndex = 0;
        this.lblParselAd.Text = "Parsel adı:";
        //
        // txtParselAd
        //
        this.txtParselAd.Location = new System.Drawing.Point(92, 18);
        this.txtParselAd.Name = "txtParselAd";
        this.txtParselAd.Size = new System.Drawing.Size(180, 23);
        this.txtParselAd.TabIndex = 1;
        //
        // lblUrun
        //
        this.lblUrun.AutoSize = true;
        this.lblUrun.Location = new System.Drawing.Point(286, 22);
        this.lblUrun.Name = "lblUrun";
        this.lblUrun.Size = new System.Drawing.Size(37, 15);
        this.lblUrun.TabIndex = 2;
        this.lblUrun.Text = "Ürün:";
        //
        // cmbUrun
        //
        this.cmbUrun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbUrun.FormattingEnabled = true;
        this.cmbUrun.Location = new System.Drawing.Point(330, 18);
        this.cmbUrun.Name = "cmbUrun";
        this.cmbUrun.Size = new System.Drawing.Size(170, 23);
        this.cmbUrun.TabIndex = 3;
        //
        // lblAlan
        //
        this.lblAlan.AutoSize = true;
        this.lblAlan.Location = new System.Drawing.Point(512, 22);
        this.lblAlan.Name = "lblAlan";
        this.lblAlan.Size = new System.Drawing.Size(74, 15);
        this.lblAlan.TabIndex = 4;
        this.lblAlan.Text = "Alan (dekar):";
        //
        // nudAlan
        //
        this.nudAlan.DecimalPlaces = 1;
        this.nudAlan.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
        this.nudAlan.Location = new System.Drawing.Point(592, 18);
        this.nudAlan.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
        this.nudAlan.Name = "nudAlan";
        this.nudAlan.Size = new System.Drawing.Size(104, 23);
        this.nudAlan.TabIndex = 5;
        this.nudAlan.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
        //
        // btnParselEkle
        //
        this.btnParselEkle.Location = new System.Drawing.Point(18, 54);
        this.btnParselEkle.Name = "btnParselEkle";
        this.btnParselEkle.Size = new System.Drawing.Size(112, 30);
        this.btnParselEkle.TabIndex = 6;
        this.btnParselEkle.Text = "Parsel Ekle";
        this.btnParselEkle.UseVisualStyleBackColor = true;
        //
        // btnParselSil
        //
        this.btnParselSil.Location = new System.Drawing.Point(138, 54);
        this.btnParselSil.Name = "btnParselSil";
        this.btnParselSil.Size = new System.Drawing.Size(154, 30);
        this.btnParselSil.TabIndex = 7;
        this.btnParselSil.Text = "Seçili Parseli Sil";
        this.btnParselSil.UseVisualStyleBackColor = true;
        //
        // lblParselBilgi
        //
        this.lblParselBilgi.AutoSize = true;
        this.lblParselBilgi.Location = new System.Drawing.Point(18, 94);
        this.lblParselBilgi.MaximumSize = new System.Drawing.Size(960, 0);
        this.lblParselBilgi.Name = "lblParselBilgi";
        this.lblParselBilgi.Size = new System.Drawing.Size(905, 30);
        this.lblParselBilgi.TabIndex = 8;
        this.lblParselBilgi.Text = "Parsel: tarlanızın / bahçenizin bir bölümü. Ürünü seçmeniz yeterli: her ürün, takip edilmesi gereken zararlı listesini kendisi getirir.";
        //
        // dgvParseller
        //
        this.dgvParseller.AllowUserToAddRows = false;
        this.dgvParseller.AllowUserToDeleteRows = false;
        this.dgvParseller.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvParseller.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvParseller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvParseller.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colParsel,
            this.colUrun,
            this.colAlan,
            this.colZararlilar,
            this.colMaliyet});
        this.dgvParseller.Location = new System.Drawing.Point(18, 140);
        this.dgvParseller.MultiSelect = false;
        this.dgvParseller.Name = "dgvParseller";
        this.dgvParseller.ReadOnly = true;
        this.dgvParseller.RowHeadersVisible = false;
        this.dgvParseller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvParseller.Size = new System.Drawing.Size(980, 444);
        this.dgvParseller.TabIndex = 9;
        //
        // colParsel
        //
        this.colParsel.FillWeight = 90F;
        this.colParsel.HeaderText = "Parsel";
        this.colParsel.Name = "colParsel";
        this.colParsel.ReadOnly = true;
        //
        // colUrun
        //
        this.colUrun.FillWeight = 90F;
        this.colUrun.HeaderText = "Ürün";
        this.colUrun.Name = "colUrun";
        this.colUrun.ReadOnly = true;
        //
        // colAlan
        //
        this.colAlan.FillWeight = 60F;
        this.colAlan.HeaderText = "Alan (da)";
        this.colAlan.Name = "colAlan";
        this.colAlan.ReadOnly = true;
        //
        // colZararlilar
        //
        this.colZararlilar.FillWeight = 180F;
        this.colZararlilar.HeaderText = "Takip edilen zararlılar";
        this.colZararlilar.Name = "colZararlilar";
        this.colZararlilar.ReadOnly = true;
        //
        // colMaliyet
        //
        this.colMaliyet.FillWeight = 95F;
        this.colMaliyet.HeaderText = "İlaçlama maliyeti (TL)";
        this.colMaliyet.Name = "colMaliyet";
        this.colMaliyet.ReadOnly = true;
        //
        // lblHavaTarih
        //
        this.lblHavaTarih.AutoSize = true;
        this.lblHavaTarih.Location = new System.Drawing.Point(18, 19);
        this.lblHavaTarih.Name = "lblHavaTarih";
        this.lblHavaTarih.Size = new System.Drawing.Size(37, 15);
        this.lblHavaTarih.TabIndex = 0;
        this.lblHavaTarih.Text = "Tarih:";
        //
        // dtpHavaTarih
        //
        this.dtpHavaTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpHavaTarih.Location = new System.Drawing.Point(66, 15);
        this.dtpHavaTarih.Name = "dtpHavaTarih";
        this.dtpHavaTarih.Size = new System.Drawing.Size(132, 23);
        this.dtpHavaTarih.TabIndex = 1;
        //
        // lblMin
        //
        this.lblMin.AutoSize = true;
        this.lblMin.Location = new System.Drawing.Point(218, 19);
        this.lblMin.Name = "lblMin";
        this.lblMin.Size = new System.Drawing.Size(143, 15);
        this.lblMin.TabIndex = 2;
        this.lblMin.Text = "En düşük sıcaklık (°C):";
        //
        // nudMin
        //
        this.nudMin.DecimalPlaces = 1;
        this.nudMin.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
        this.nudMin.Location = new System.Drawing.Point(364, 15);
        this.nudMin.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
        this.nudMin.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
        this.nudMin.Name = "nudMin";
        this.nudMin.Size = new System.Drawing.Size(88, 23);
        this.nudMin.TabIndex = 3;
        //
        // lblMax
        //
        this.lblMax.AutoSize = true;
        this.lblMax.Location = new System.Drawing.Point(472, 19);
        this.lblMax.Name = "lblMax";
        this.lblMax.Size = new System.Drawing.Size(143, 15);
        this.lblMax.TabIndex = 4;
        this.lblMax.Text = "En yüksek sıcaklık (°C):";
        //
        // nudMax
        //
        this.nudMax.DecimalPlaces = 1;
        this.nudMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
        this.nudMax.Location = new System.Drawing.Point(618, 15);
        this.nudMax.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
        this.nudMax.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
        this.nudMax.Name = "nudMax";
        this.nudMax.Size = new System.Drawing.Size(88, 23);
        this.nudMax.TabIndex = 5;
        //
        // lblAksam
        //
        this.lblAksam.AutoSize = true;
        this.lblAksam.Location = new System.Drawing.Point(18, 59);
        this.lblAksam.Name = "lblAksam";
        this.lblAksam.Size = new System.Drawing.Size(132, 15);
        this.lblAksam.TabIndex = 6;
        this.lblAksam.Text = "Akşam sıcaklığı (°C):";
        //
        // nudAksam
        //
        this.nudAksam.DecimalPlaces = 1;
        this.nudAksam.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
        this.nudAksam.Location = new System.Drawing.Point(154, 55);
        this.nudAksam.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
        this.nudAksam.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
        this.nudAksam.Name = "nudAksam";
        this.nudAksam.Size = new System.Drawing.Size(88, 23);
        this.nudAksam.TabIndex = 7;
        //
        // lblIslaklik
        //
        this.lblIslaklik.AutoSize = true;
        this.lblIslaklik.Location = new System.Drawing.Point(270, 59);
        this.lblIslaklik.Name = "lblIslaklik";
        this.lblIslaklik.Size = new System.Drawing.Size(143, 15);
        this.lblIslaklik.TabIndex = 8;
        this.lblIslaklik.Text = "Yaprak ıslaklığı (saat):";
        //
        // nudIslaklik
        //
        this.nudIslaklik.DecimalPlaces = 1;
        this.nudIslaklik.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
        this.nudIslaklik.Location = new System.Drawing.Point(416, 55);
        this.nudIslaklik.Maximum = new decimal(new int[] {
            100,
            0,
            0,
            0});
        this.nudIslaklik.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
        this.nudIslaklik.Name = "nudIslaklik";
        this.nudIslaklik.Size = new System.Drawing.Size(88, 23);
        this.nudIslaklik.TabIndex = 9;
        //
        // btnHavaEkle
        //
        this.btnHavaEkle.Location = new System.Drawing.Point(530, 52);
        this.btnHavaEkle.Name = "btnHavaEkle";
        this.btnHavaEkle.Size = new System.Drawing.Size(120, 29);
        this.btnHavaEkle.TabIndex = 10;
        this.btnHavaEkle.Text = "Kaydı Ekle";
        this.btnHavaEkle.UseVisualStyleBackColor = true;
        //
        // btnHavaSil
        //
        this.btnHavaSil.Location = new System.Drawing.Point(660, 52);
        this.btnHavaSil.Name = "btnHavaSil";
        this.btnHavaSil.Size = new System.Drawing.Size(160, 29);
        this.btnHavaSil.TabIndex = 11;
        this.btnHavaSil.Text = "Seçili Kaydı Sil";
        this.btnHavaSil.UseVisualStyleBackColor = true;
        //
        // lblHavaBilgi
        //
        this.lblHavaBilgi.AutoSize = true;
        this.lblHavaBilgi.Location = new System.Drawing.Point(18, 94);
        this.lblHavaBilgi.MaximumSize = new System.Drawing.Size(960, 0);
        this.lblHavaBilgi.Name = "lblHavaBilgi";
        this.lblHavaBilgi.Size = new System.Drawing.Size(946, 30);
        this.lblHavaBilgi.TabIndex = 12;
        this.lblHavaBilgi.Text = "Akşam sıcaklığı zararlıların akşam etkinliğini değerlendirmede kullanılır. Yaprak ıslaklığı, yağmur veya çiy nedeniyle yaprağın ıslak kaldığı süredir.";
        //
        // dgvHava
        //
        this.dgvHava.AllowUserToAddRows = false;
        this.dgvHava.AllowUserToDeleteRows = false;
        this.dgvHava.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvHava.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvHava.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvHava.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHavaTarih,
            this.colHavaMin,
            this.colHavaMax,
            this.colHavaOrtalama,
            this.colHavaAksam,
            this.colHavaIslaklik});
        this.dgvHava.Location = new System.Drawing.Point(18, 140);
        this.dgvHava.MultiSelect = false;
        this.dgvHava.Name = "dgvHava";
        this.dgvHava.ReadOnly = true;
        this.dgvHava.RowHeadersVisible = false;
        this.dgvHava.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvHava.Size = new System.Drawing.Size(980, 444);
        this.dgvHava.TabIndex = 13;
        //
        // colHavaTarih
        //
        this.colHavaTarih.FillWeight = 75F;
        this.colHavaTarih.HeaderText = "Tarih";
        this.colHavaTarih.Name = "colHavaTarih";
        this.colHavaTarih.ReadOnly = true;
        //
        // colHavaMin
        //
        this.colHavaMin.FillWeight = 90F;
        this.colHavaMin.HeaderText = "En düşük (°C)";
        this.colHavaMin.Name = "colHavaMin";
        this.colHavaMin.ReadOnly = true;
        //
        // colHavaMax
        //
        this.colHavaMax.FillWeight = 90F;
        this.colHavaMax.HeaderText = "En yüksek (°C)";
        this.colHavaMax.Name = "colHavaMax";
        this.colHavaMax.ReadOnly = true;
        //
        // colHavaOrtalama
        //
        this.colHavaOrtalama.FillWeight = 90F;
        this.colHavaOrtalama.HeaderText = "Ortalama (°C)";
        this.colHavaOrtalama.Name = "colHavaOrtalama";
        this.colHavaOrtalama.ReadOnly = true;
        //
        // colHavaAksam
        //
        this.colHavaAksam.FillWeight = 80F;
        this.colHavaAksam.HeaderText = "Akşam (°C)";
        this.colHavaAksam.Name = "colHavaAksam";
        this.colHavaAksam.ReadOnly = true;
        //
        // colHavaIslaklik
        //
        this.colHavaIslaklik.FillWeight = 90F;
        this.colHavaIslaklik.HeaderText = "Islaklık (saat)";
        this.colHavaIslaklik.Name = "colHavaIslaklik";
        this.colHavaIslaklik.ReadOnly = true;
        //
        // lblSayimParsel
        //
        this.lblSayimParsel.AutoSize = true;
        this.lblSayimParsel.Location = new System.Drawing.Point(18, 22);
        this.lblSayimParsel.Name = "lblSayimParsel";
        this.lblSayimParsel.Size = new System.Drawing.Size(43, 15);
        this.lblSayimParsel.TabIndex = 0;
        this.lblSayimParsel.Text = "Parsel:";
        //
        // cmbSayimParsel
        //
        this.cmbSayimParsel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbSayimParsel.FormattingEnabled = true;
        this.cmbSayimParsel.Location = new System.Drawing.Point(68, 18);
        this.cmbSayimParsel.Name = "cmbSayimParsel";
        this.cmbSayimParsel.Size = new System.Drawing.Size(200, 23);
        this.cmbSayimParsel.TabIndex = 1;
        //
        // lblSayimZararli
        //
        this.lblSayimZararli.AutoSize = true;
        this.lblSayimZararli.Location = new System.Drawing.Point(286, 22);
        this.lblSayimZararli.Name = "lblSayimZararli";
        this.lblSayimZararli.Size = new System.Drawing.Size(45, 15);
        this.lblSayimZararli.TabIndex = 2;
        this.lblSayimZararli.Text = "Zararlı:";
        //
        // cmbSayimZararli
        //
        this.cmbSayimZararli.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbSayimZararli.FormattingEnabled = true;
        this.cmbSayimZararli.Location = new System.Drawing.Point(338, 18);
        this.cmbSayimZararli.Name = "cmbSayimZararli";
        this.cmbSayimZararli.Size = new System.Drawing.Size(230, 23);
        this.cmbSayimZararli.TabIndex = 3;
        //
        // lblSayimTarih
        //
        this.lblSayimTarih.AutoSize = true;
        this.lblSayimTarih.Location = new System.Drawing.Point(590, 22);
        this.lblSayimTarih.Name = "lblSayimTarih";
        this.lblSayimTarih.Size = new System.Drawing.Size(78, 15);
        this.lblSayimTarih.TabIndex = 4;
        this.lblSayimTarih.Text = "Sayım tarihi:";
        //
        // dtpSayimTarih
        //
        this.dtpSayimTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpSayimTarih.Location = new System.Drawing.Point(676, 18);
        this.dtpSayimTarih.Name = "dtpSayimTarih";
        this.dtpSayimTarih.Size = new System.Drawing.Size(132, 23);
        this.dtpSayimTarih.TabIndex = 5;
        //
        // lblIncelenen
        //
        this.lblIncelenen.AutoSize = true;
        this.lblIncelenen.Location = new System.Drawing.Point(18, 66);
        this.lblIncelenen.Name = "lblIncelenen";
        this.lblIncelenen.Size = new System.Drawing.Size(68, 15);
        this.lblIncelenen.TabIndex = 6;
        this.lblIncelenen.Text = "İncelenen:";
        //
        // nudIncelenen
        //
        this.nudIncelenen.Location = new System.Drawing.Point(270, 62);
        this.nudIncelenen.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
        this.nudIncelenen.Name = "nudIncelenen";
        this.nudIncelenen.Size = new System.Drawing.Size(110, 23);
        this.nudIncelenen.TabIndex = 7;
        //
        // lblBulunan
        //
        this.lblBulunan.AutoSize = true;
        this.lblBulunan.Location = new System.Drawing.Point(18, 100);
        this.lblBulunan.Name = "lblBulunan";
        this.lblBulunan.Size = new System.Drawing.Size(55, 15);
        this.lblBulunan.TabIndex = 8;
        this.lblBulunan.Text = "Bulunan:";
        //
        // nudBulunan
        //
        this.nudBulunan.Location = new System.Drawing.Point(270, 96);
        this.nudBulunan.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
        this.nudBulunan.Name = "nudBulunan";
        this.nudBulunan.Size = new System.Drawing.Size(110, 23);
        this.nudBulunan.TabIndex = 9;
        //
        // btnSayimEkle
        //
        this.btnSayimEkle.Location = new System.Drawing.Point(400, 93);
        this.btnSayimEkle.Name = "btnSayimEkle";
        this.btnSayimEkle.Size = new System.Drawing.Size(150, 29);
        this.btnSayimEkle.TabIndex = 10;
        this.btnSayimEkle.Text = "Sayımı Kaydet";
        this.btnSayimEkle.UseVisualStyleBackColor = true;
        //
        // lblTalimatBaslik
        //
        this.lblTalimatBaslik.AutoSize = true;
        this.lblTalimatBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblTalimatBaslik.Location = new System.Drawing.Point(18, 142);
        this.lblTalimatBaslik.Name = "lblTalimatBaslik";
        this.lblTalimatBaslik.Size = new System.Drawing.Size(88, 15);
        this.lblTalimatBaslik.TabIndex = 11;
        this.lblTalimatBaslik.Text = "Nasıl sayılır?";
        //
        // lblTalimat
        //
        this.lblTalimat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.lblTalimat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblTalimat.Location = new System.Drawing.Point(18, 168);
        this.lblTalimat.Name = "lblTalimat";
        this.lblTalimat.Padding = new System.Windows.Forms.Padding(8);
        this.lblTalimat.Size = new System.Drawing.Size(980, 96);
        this.lblTalimat.TabIndex = 12;
        this.lblTalimat.Text = "Bu parselde sayımla izlenen zararlı yoksa liste boş kalır (elma ve bağ zararlıları sayımla değil, hava kayıtlarıyla izlenir).";
        this.lblTalimat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblBirim
        //
        this.lblBirim.AutoSize = true;
        this.lblBirim.Location = new System.Drawing.Point(18, 280);
        this.lblBirim.Name = "lblBirim";
        this.lblBirim.Size = new System.Drawing.Size(198, 15);
        this.lblBirim.TabIndex = 13;
        this.lblBirim.Text = "Sonuç bu birimle değerlendirilir: ";
        //
        // lblIlacParsel
        //
        this.lblIlacParsel.AutoSize = true;
        this.lblIlacParsel.Location = new System.Drawing.Point(18, 22);
        this.lblIlacParsel.Name = "lblIlacParsel";
        this.lblIlacParsel.Size = new System.Drawing.Size(43, 15);
        this.lblIlacParsel.TabIndex = 0;
        this.lblIlacParsel.Text = "Parsel:";
        //
        // cmbIlacParsel
        //
        this.cmbIlacParsel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbIlacParsel.FormattingEnabled = true;
        this.cmbIlacParsel.Location = new System.Drawing.Point(68, 18);
        this.cmbIlacParsel.Name = "cmbIlacParsel";
        this.cmbIlacParsel.Size = new System.Drawing.Size(205, 23);
        this.cmbIlacParsel.TabIndex = 1;
        //
        // lblIlacHedef
        //
        this.lblIlacHedef.AutoSize = true;
        this.lblIlacHedef.Location = new System.Drawing.Point(290, 22);
        this.lblIlacHedef.Name = "lblIlacHedef";
        this.lblIlacHedef.Size = new System.Drawing.Size(82, 15);
        this.lblIlacHedef.TabIndex = 2;
        this.lblIlacHedef.Text = "Hedef zararlı:";
        //
        // cmbIlacHedef
        //
        this.cmbIlacHedef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbIlacHedef.FormattingEnabled = true;
        this.cmbIlacHedef.Location = new System.Drawing.Point(378, 18);
        this.cmbIlacHedef.Name = "cmbIlacHedef";
        this.cmbIlacHedef.Size = new System.Drawing.Size(210, 23);
        this.cmbIlacHedef.TabIndex = 3;
        //
        // lblIlacTarih
        //
        this.lblIlacTarih.AutoSize = true;
        this.lblIlacTarih.Location = new System.Drawing.Point(606, 22);
        this.lblIlacTarih.Name = "lblIlacTarih";
        this.lblIlacTarih.Size = new System.Drawing.Size(96, 15);
        this.lblIlacTarih.TabIndex = 4;
        this.lblIlacTarih.Text = "Uygulama tarihi:";
        //
        // dtpIlacTarih
        //
        this.dtpIlacTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpIlacTarih.Location = new System.Drawing.Point(708, 18);
        this.dtpIlacTarih.Name = "dtpIlacTarih";
        this.dtpIlacTarih.Size = new System.Drawing.Size(132, 23);
        this.dtpIlacTarih.TabIndex = 5;
        //
        // lblIlacAdi
        //
        this.lblIlacAdi.AutoSize = true;
        this.lblIlacAdi.Location = new System.Drawing.Point(18, 66);
        this.lblIlacAdi.Name = "lblIlacAdi";
        this.lblIlacAdi.Size = new System.Drawing.Size(54, 15);
        this.lblIlacAdi.TabIndex = 6;
        this.lblIlacAdi.Text = "İlaç adı:";
        //
        // txtIlacAdi
        //
        this.txtIlacAdi.Location = new System.Drawing.Point(78, 62);
        this.txtIlacAdi.Name = "txtIlacAdi";
        this.txtIlacAdi.Size = new System.Drawing.Size(190, 23);
        this.txtIlacAdi.TabIndex = 7;
        //
        // lblHasatGun
        //
        this.lblHasatGun.AutoSize = true;
        this.lblHasatGun.Location = new System.Drawing.Point(284, 66);
        this.lblHasatGun.Name = "lblHasatGun";
        this.lblHasatGun.Size = new System.Drawing.Size(136, 15);
        this.lblHasatGun.TabIndex = 8;
        this.lblHasatGun.Text = "Hasat aralığı (gün):";
        //
        // nudHasatGun
        //
        this.nudHasatGun.Location = new System.Drawing.Point(426, 62);
        this.nudHasatGun.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
        this.nudHasatGun.Name = "nudHasatGun";
        this.nudHasatGun.Size = new System.Drawing.Size(90, 23);
        this.nudHasatGun.TabIndex = 9;
        //
        // lblDekarMaliyet
        //
        this.lblDekarMaliyet.AutoSize = true;
        this.lblDekarMaliyet.Location = new System.Drawing.Point(532, 66);
        this.lblDekarMaliyet.Name = "lblDekarMaliyet";
        this.lblDekarMaliyet.Size = new System.Drawing.Size(158, 15);
        this.lblDekarMaliyet.TabIndex = 10;
        this.lblDekarMaliyet.Text = "Dekar başına maliyet (TL):";
        //
        // nudDekarMaliyet
        //
        this.nudDekarMaliyet.DecimalPlaces = 2;
        this.nudDekarMaliyet.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
        this.nudDekarMaliyet.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
        this.nudDekarMaliyet.Location = new System.Drawing.Point(696, 62);
        this.nudDekarMaliyet.Name = "nudDekarMaliyet";
        this.nudDekarMaliyet.Size = new System.Drawing.Size(120, 23);
        this.nudDekarMaliyet.TabIndex = 11;
        //
        // lblIlacAlan
        //
        this.lblIlacAlan.AutoSize = true;
        this.lblIlacAlan.Location = new System.Drawing.Point(18, 110);
        this.lblIlacAlan.Name = "lblIlacAlan";
        this.lblIlacAlan.Size = new System.Drawing.Size(147, 15);
        this.lblIlacAlan.TabIndex = 12;
        this.lblIlacAlan.Text = "Uygulanan alan (dekar):";
        //
        // nudIlacAlan
        //
        this.nudIlacAlan.DecimalPlaces = 1;
        this.nudIlacAlan.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
        this.nudIlacAlan.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
        this.nudIlacAlan.Location = new System.Drawing.Point(170, 106);
        this.nudIlacAlan.Name = "nudIlacAlan";
        this.nudIlacAlan.Size = new System.Drawing.Size(110, 23);
        this.nudIlacAlan.TabIndex = 13;
        //
        // btnIlaclamaEkle
        //
        this.btnIlaclamaEkle.Location = new System.Drawing.Point(302, 103);
        this.btnIlaclamaEkle.Name = "btnIlaclamaEkle";
        this.btnIlaclamaEkle.Size = new System.Drawing.Size(170, 29);
        this.btnIlaclamaEkle.TabIndex = 14;
        this.btnIlaclamaEkle.Text = "İlaçlamayı Kaydet";
        this.btnIlaclamaEkle.UseVisualStyleBackColor = true;
        //
        // lblIlacBilgi
        //
        this.lblIlacBilgi.AutoSize = true;
        this.lblIlacBilgi.Location = new System.Drawing.Point(18, 151);
        this.lblIlacBilgi.MaximumSize = new System.Drawing.Size(960, 0);
        this.lblIlacBilgi.Name = "lblIlacBilgi";
        this.lblIlacBilgi.Size = new System.Drawing.Size(922, 30);
        this.lblIlacBilgi.TabIndex = 15;
        this.lblIlacBilgi.Text = "Hasat aralığı (bekleme süresi) ilacın etiketinde yazar; program bu süre dolana kadar hasat uyarısı verir.";
        //
        // lblKayitParsel
        //
        this.lblKayitParsel.AutoSize = true;
        this.lblKayitParsel.Location = new System.Drawing.Point(18, 22);
        this.lblKayitParsel.Name = "lblKayitParsel";
        this.lblKayitParsel.Size = new System.Drawing.Size(43, 15);
        this.lblKayitParsel.TabIndex = 0;
        this.lblKayitParsel.Text = "Parsel:";
        //
        // cmbKayitParsel
        //
        this.cmbKayitParsel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKayitParsel.FormattingEnabled = true;
        this.cmbKayitParsel.Location = new System.Drawing.Point(68, 18);
        this.cmbKayitParsel.Name = "cmbKayitParsel";
        this.cmbKayitParsel.Size = new System.Drawing.Size(220, 23);
        this.cmbKayitParsel.TabIndex = 1;
        //
        // btnKayitSil
        //
        this.btnKayitSil.Location = new System.Drawing.Point(306, 16);
        this.btnKayitSil.Name = "btnKayitSil";
        this.btnKayitSil.Size = new System.Drawing.Size(155, 29);
        this.btnKayitSil.TabIndex = 2;
        this.btnKayitSil.Text = "Seçili Kaydı Sil";
        this.btnKayitSil.UseVisualStyleBackColor = true;
        //
        // dgvKayitlar
        //
        this.dgvKayitlar.AllowUserToAddRows = false;
        this.dgvKayitlar.AllowUserToDeleteRows = false;
        this.dgvKayitlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvKayitlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvKayitlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvKayitlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKayitTarih,
            this.colKayitTuru,
            this.colKayitOzet});
        this.dgvKayitlar.Location = new System.Drawing.Point(18, 60);
        this.dgvKayitlar.MultiSelect = false;
        this.dgvKayitlar.Name = "dgvKayitlar";
        this.dgvKayitlar.ReadOnly = true;
        this.dgvKayitlar.RowHeadersVisible = false;
        this.dgvKayitlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvKayitlar.Size = new System.Drawing.Size(980, 524);
        this.dgvKayitlar.TabIndex = 3;
        //
        // colKayitTarih
        //
        this.colKayitTarih.FillWeight = 70F;
        this.colKayitTarih.HeaderText = "Tarih";
        this.colKayitTarih.Name = "colKayitTarih";
        this.colKayitTarih.ReadOnly = true;
        //
        // colKayitTuru
        //
        this.colKayitTuru.FillWeight = 60F;
        this.colKayitTuru.HeaderText = "Tür";
        this.colKayitTuru.Name = "colKayitTuru";
        this.colKayitTuru.ReadOnly = true;
        //
        // colKayitOzet
        //
        this.colKayitOzet.FillWeight = 300F;
        this.colKayitOzet.HeaderText = "Özet";
        this.colKayitOzet.Name = "colKayitOzet";
        this.colKayitOzet.ReadOnly = true;
        //
        // lblDegParsel
        //
        this.lblDegParsel.AutoSize = true;
        this.lblDegParsel.Location = new System.Drawing.Point(18, 22);
        this.lblDegParsel.Name = "lblDegParsel";
        this.lblDegParsel.Size = new System.Drawing.Size(43, 15);
        this.lblDegParsel.TabIndex = 0;
        this.lblDegParsel.Text = "Parsel:";
        //
        // cmbDegParsel
        //
        this.cmbDegParsel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDegParsel.FormattingEnabled = true;
        this.cmbDegParsel.Location = new System.Drawing.Point(68, 18);
        this.cmbDegParsel.Name = "cmbDegParsel";
        this.cmbDegParsel.Size = new System.Drawing.Size(220, 23);
        this.cmbDegParsel.TabIndex = 1;
        //
        // lblDegTarih
        //
        this.lblDegTarih.AutoSize = true;
        this.lblDegTarih.Location = new System.Drawing.Point(312, 22);
        this.lblDegTarih.Name = "lblDegTarih";
        this.lblDegTarih.Size = new System.Drawing.Size(37, 15);
        this.lblDegTarih.TabIndex = 2;
        this.lblDegTarih.Text = "Tarih:";
        //
        // dtpDegTarih
        //
        this.dtpDegTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpDegTarih.Location = new System.Drawing.Point(360, 18);
        this.dtpDegTarih.Name = "dtpDegTarih";
        this.dtpDegTarih.Size = new System.Drawing.Size(132, 23);
        this.dtpDegTarih.TabIndex = 3;
        //
        // btnDegerlendir
        //
        this.btnDegerlendir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnDegerlendir.Location = new System.Drawing.Point(510, 15);
        this.btnDegerlendir.Name = "btnDegerlendir";
        this.btnDegerlendir.Size = new System.Drawing.Size(140, 30);
        this.btnDegerlendir.TabIndex = 4;
        this.btnDegerlendir.Text = "Değerlendir";
        this.btnDegerlendir.UseVisualStyleBackColor = true;
        //
        // dgvKararlar
        //
        this.dgvKararlar.AllowUserToAddRows = false;
        this.dgvKararlar.AllowUserToDeleteRows = false;
        this.dgvKararlar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvKararlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvKararlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvKararlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKararZararli,
            this.colKararYontem,
            this.colKararDurum,
            this.colKararOlculen,
            this.colKararEsik,
            this.colKararBirim});
        this.dgvKararlar.Location = new System.Drawing.Point(18, 58);
        this.dgvKararlar.MultiSelect = false;
        this.dgvKararlar.Name = "dgvKararlar";
        this.dgvKararlar.ReadOnly = true;
        this.dgvKararlar.RowHeadersVisible = false;
        this.dgvKararlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvKararlar.Size = new System.Drawing.Size(980, 360);
        this.dgvKararlar.TabIndex = 5;
        //
        // colKararZararli
        //
        this.colKararZararli.FillWeight = 130F;
        this.colKararZararli.HeaderText = "Zararlı / hastalık";
        this.colKararZararli.Name = "colKararZararli";
        this.colKararZararli.ReadOnly = true;
        //
        // colKararYontem
        //
        this.colKararYontem.FillWeight = 145F;
        this.colKararYontem.HeaderText = "Yöntem";
        this.colKararYontem.Name = "colKararYontem";
        this.colKararYontem.ReadOnly = true;
        //
        // colKararDurum
        //
        this.colKararDurum.FillWeight = 110F;
        this.colKararDurum.HeaderText = "Karar";
        this.colKararDurum.Name = "colKararDurum";
        this.colKararDurum.ReadOnly = true;
        //
        // colKararOlculen
        //
        this.colKararOlculen.FillWeight = 80F;
        this.colKararOlculen.HeaderText = "Ölçülen";
        this.colKararOlculen.Name = "colKararOlculen";
        this.colKararOlculen.ReadOnly = true;
        //
        // colKararEsik
        //
        this.colKararEsik.FillWeight = 70F;
        this.colKararEsik.HeaderText = "Eşik";
        this.colKararEsik.Name = "colKararEsik";
        this.colKararEsik.ReadOnly = true;
        //
        // colKararBirim
        //
        this.colKararBirim.FillWeight = 100F;
        this.colKararBirim.HeaderText = "Birim";
        this.colKararBirim.Name = "colKararBirim";
        this.colKararBirim.ReadOnly = true;
        //
        // lblRenkler
        //
        this.lblRenkler.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblRenkler.AutoSize = true;
        this.lblRenkler.Location = new System.Drawing.Point(18, 430);
        this.lblRenkler.Name = "lblRenkler";
        this.lblRenkler.Size = new System.Drawing.Size(566, 15);
        this.lblRenkler.TabIndex = 6;
        this.lblRenkler.Text = "Kırmızı: İLAÇLA • Sarı: TAKİPTE KAL • Yeşil: GEREK YOK • Gri: VERİ YETERSİZ";
        //
        // txtKararDetay
        //
        this.txtKararDetay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.txtKararDetay.Font = new System.Drawing.Font("Consolas", 10F);
        this.txtKararDetay.Location = new System.Drawing.Point(18, 456);
        this.txtKararDetay.Multiline = true;
        this.txtKararDetay.Name = "txtKararDetay";
        this.txtKararDetay.ReadOnly = true;
        this.txtKararDetay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtKararDetay.Size = new System.Drawing.Size(980, 128);
        this.txtKararDetay.TabIndex = 7;
        //
        // lblRaporTarih
        //
        this.lblRaporTarih.AutoSize = true;
        this.lblRaporTarih.Location = new System.Drawing.Point(18, 22);
        this.lblRaporTarih.Name = "lblRaporTarih";
        this.lblRaporTarih.Size = new System.Drawing.Size(37, 15);
        this.lblRaporTarih.TabIndex = 0;
        this.lblRaporTarih.Text = "Tarih:";
        //
        // dtpRaporTarih
        //
        this.dtpRaporTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpRaporTarih.Location = new System.Drawing.Point(66, 18);
        this.dtpRaporTarih.Name = "dtpRaporTarih";
        this.dtpRaporTarih.Size = new System.Drawing.Size(132, 23);
        this.dtpRaporTarih.TabIndex = 1;
        //
        // btnUyarilar
        //
        this.btnUyarilar.Location = new System.Drawing.Point(218, 16);
        this.btnUyarilar.Name = "btnUyarilar";
        this.btnUyarilar.Size = new System.Drawing.Size(150, 29);
        this.btnUyarilar.TabIndex = 2;
        this.btnUyarilar.Text = "Uyarıları Göster";
        this.btnUyarilar.UseVisualStyleBackColor = true;
        //
        // btnSezonRaporu
        //
        this.btnSezonRaporu.Location = new System.Drawing.Point(380, 16);
        this.btnSezonRaporu.Name = "btnSezonRaporu";
        this.btnSezonRaporu.Size = new System.Drawing.Size(130, 29);
        this.btnSezonRaporu.TabIndex = 3;
        this.btnSezonRaporu.Text = "Sezon Raporu";
        this.btnSezonRaporu.UseVisualStyleBackColor = true;
        //
        // lstUyarilar
        //
        this.lstUyarilar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
        this.lstUyarilar.FormattingEnabled = true;
        this.lstUyarilar.ItemHeight = 15;
        this.lstUyarilar.HorizontalScrollbar = true;
        this.lstUyarilar.Location = new System.Drawing.Point(18, 60);
        this.lstUyarilar.Name = "lstUyarilar";
        this.lstUyarilar.Size = new System.Drawing.Size(360, 529);
        this.lstUyarilar.TabIndex = 4;
        //
        // txtRapor
        //
        this.txtRapor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        this.txtRapor.Font = new System.Drawing.Font("Consolas", 10F);
        this.txtRapor.Location = new System.Drawing.Point(390, 60);
        this.txtRapor.Multiline = true;
        this.txtRapor.Name = "txtRapor";
        this.txtRapor.ReadOnly = true;
        this.txtRapor.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.txtRapor.Size = new System.Drawing.Size(608, 524);
        this.txtRapor.TabIndex = 5;
        this.txtRapor.WordWrap = false;
        //
        // AnaForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1024, 680);
        this.Controls.Add(this.tabControl);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.menuStrip);
        this.MainMenuStrip = this.menuStrip;
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Name = "AnaForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "İlaçlamalı mıyım?";
        ((System.ComponentModel.ISupportInitialize)(this.nudMin)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMax)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudAksam)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudIslaklik)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvHava)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudIncelenen)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudBulunan)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudHasatGun)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudDekarMaliyet)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudIlacAlan)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKayitlar)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKararlar)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudAlan)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvParseller)).EndInit();
        this.menuStrip.ResumeLayout(false);
        this.menuStrip.PerformLayout();
        this.tabControl.ResumeLayout(false);
        this.tabParseller.ResumeLayout(false);
        this.tabParseller.PerformLayout();
        this.tabHava.ResumeLayout(false);
        this.tabHava.PerformLayout();
        this.tabSayim.ResumeLayout(false);
        this.tabSayim.PerformLayout();
        this.tabIlaclama.ResumeLayout(false);
        this.tabIlaclama.PerformLayout();
        this.tabKayitlar.ResumeLayout(false);
        this.tabKayitlar.PerformLayout();
        this.tabDegerlendirme.ResumeLayout(false);
        this.tabDegerlendirme.PerformLayout();
        this.tabRapor.ResumeLayout(false);
        this.tabRapor.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
