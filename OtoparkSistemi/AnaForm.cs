using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using OtoparkSistemi.Data;
using OtoparkSistemi.Models;

namespace OtoparkSistemi
{
    /// <summary>
    /// Ana pencere. Arayüz tasarım ekranı yerine kodla oluşturulur (ArayuzuOlustur metodu).
    /// </summary>
    [DesignerCategory("Code")]
    public class AnaForm : Form
    {
        private const int Kapasite = 20;

        private readonly OtoparkYonetici yonetici = new OtoparkYonetici(Kapasite);

        // PostgreSQL işlemleri için depo sınıfı. dbHazir false ise uygulama "geçici modda" (kayıt saklamadan) çalışır.
        private readonly ParkKaydiDeposu parkDeposu = new ParkKaydiDeposu();
        private bool dbHazir = false;

        // Simülasyon saati: gerçek saatten bağımsız ilerler, böylece sunumda zamanı hızlandırabiliriz.
        private DateTime simdi = DateTime.Now;
        private int hiz = 60;
        private readonly int[] hizDegerleri = { 1, 60, 600, 3600 };

        // Arayüz elemanları
        private TextBox txtPlaka;
        private ComboBox cmbTur;
        private ComboBox cmbHiz;
        private Button btnGiris;
        private Button btnCikis;
        private Button btnZaman;
        private Button btnSaatIleri;
        private Button btnDemo;
        private Button btnRaporKaydet;
        private Button btnSifirla;
        private Label lblSaat;
        private Label lblDoluluk;
        private Label lblMesaj;
        private ProgressBar prgDoluluk;
        private TabControl sekmeler;
        private TabPage tpRapor;
        private DataGridView dgvIcerde;
        private DataGridView dgvGecmis;
        private TextBox txtRapor;
        private DataGridView dgvOzet;
        private Button btnOop;
        private Button btnSqlYenile;
        private Label lblSqlOzet;
        private TabPage tpSql;
        private DataGridView dgvSqlTur;
        private DataGridView dgvSqlGun;
        private readonly Timer zamanlayici = new Timer();

        public AnaForm()
        {
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;

            Text = "Otopark Yönetim Sistemi";
            Size = new Size(1120, 740);
            MinimumSize = new Size(1000, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            ArayuzuOlustur();
            VeriyiYukle();

            zamanlayici.Interval = 1000; // her 1 gerçek saniyede bir tik
            zamanlayici.Tick += ZamanlayiciTick;
            zamanlayici.Start();

            GecmisiYenile();
            GorunumuYenile();
        }

        // =====================================================================
        //  ARAYÜZ OLUŞTURMA
        // =====================================================================

        private void ArayuzuOlustur()
        {
            TableLayoutPanel ana = new TableLayoutPanel();
            ana.Dock = DockStyle.Fill;
            ana.ColumnCount = 1;
            ana.RowCount = 3;
            ana.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
            ana.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(ana);

            ana.Controls.Add(UstPaneliOlustur(), 0, 0);
            ana.Controls.Add(DurumPaneliOlustur(), 0, 1);
            ana.Controls.Add(SekmeleriOlustur(), 0, 2);

            AcceptButton = btnGiris; // Enter tuşu = Araç Girişi
        }

        private Panel UstPaneliOlustur()
        {
            Panel ust = new Panel();
            ust.Dock = DockStyle.Fill;

            // ---- Giriş / çıkış grubu ----
            GroupBox grpGiris = new GroupBox();
            grpGiris.Text = "Araç Giriş / Çıkış";
            grpGiris.Location = new Point(8, 4);
            grpGiris.Size = new Size(540, 104);

            Label lblPlaka = new Label();
            lblPlaka.Text = "Plaka:";
            lblPlaka.Location = new Point(12, 33);
            lblPlaka.AutoSize = true;

            txtPlaka = new TextBox();
            txtPlaka.Location = new Point(70, 29);
            txtPlaka.Size = new Size(150, 27);
            txtPlaka.PlaceholderText = "43 ABC 123";

            Label lblTur = new Label();
            lblTur.Text = "Tür:";
            lblTur.Location = new Point(235, 33);
            lblTur.AutoSize = true;

            cmbTur = new ComboBox();
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Location = new Point(280, 29);
            cmbTur.Size = new Size(240, 27);
            foreach (string tur in AracFabrikasi.Turler)
            {
                cmbTur.Items.Add(tur);
            }
            cmbTur.SelectedIndex = 0;

            btnGiris = DugmeOlustur("Araç Girişi Yap", 160);
            btnGiris.Location = new Point(12, 64);
            btnGiris.Click += BtnGiris_Click;

            btnCikis = DugmeOlustur("Seçili Aracı Çıkar", 200);
            btnCikis.Location = new Point(182, 64);
            btnCikis.Click += BtnCikis_Click;

            grpGiris.Controls.Add(lblPlaka);
            grpGiris.Controls.Add(txtPlaka);
            grpGiris.Controls.Add(lblTur);
            grpGiris.Controls.Add(cmbTur);
            grpGiris.Controls.Add(btnGiris);
            grpGiris.Controls.Add(btnCikis);

            // ---- Simülasyon grubu ----
            GroupBox grpSim = new GroupBox();
            grpSim.Text = "Zaman Simülasyonu";
            grpSim.Location = new Point(556, 4);
            grpSim.Size = new Size(520, 104);

            Label lblSaatBaslik = new Label();
            lblSaatBaslik.Text = "Otopark saati:";
            lblSaatBaslik.Location = new Point(12, 30);
            lblSaatBaslik.AutoSize = true;

            lblSaat = new Label();
            lblSaat.Location = new Point(130, 25);
            lblSaat.Size = new Size(250, 30);
            lblSaat.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

            Label lblHiz = new Label();
            lblHiz.Text = "Hız:";
            lblHiz.Location = new Point(12, 70);
            lblHiz.AutoSize = true;

            cmbHiz = new ComboBox();
            cmbHiz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHiz.Location = new Point(55, 66);
            cmbHiz.Size = new Size(210, 27);
            cmbHiz.Items.Add("1x (gerçek zaman)");
            cmbHiz.Items.Add("60x (1 sn = 1 dk)");
            cmbHiz.Items.Add("600x (1 sn = 10 dk)");
            cmbHiz.Items.Add("3600x (1 sn = 1 saat)");
            cmbHiz.SelectedIndexChanged += CmbHiz_SelectedIndexChanged;
            cmbHiz.SelectedIndex = 1;

            btnZaman = DugmeOlustur("Durdur", 100);
            btnZaman.Location = new Point(275, 63);
            btnZaman.Click += BtnZaman_Click;

            btnSaatIleri = DugmeOlustur("+1 saat", 100);
            btnSaatIleri.Location = new Point(383, 63);
            btnSaatIleri.Click += BtnSaatIleri_Click;

            grpSim.Controls.Add(lblSaatBaslik);
            grpSim.Controls.Add(lblSaat);
            grpSim.Controls.Add(lblHiz);
            grpSim.Controls.Add(cmbHiz);
            grpSim.Controls.Add(btnZaman);
            grpSim.Controls.Add(btnSaatIleri);

            ust.Controls.Add(grpGiris);
            ust.Controls.Add(grpSim);
            return ust;
        }

        private Panel DurumPaneliOlustur()
        {
            Panel durum = new Panel();
            durum.Dock = DockStyle.Fill;

            lblDoluluk = new Label();
            lblDoluluk.Location = new Point(12, 13);
            lblDoluluk.Size = new Size(230, 25);

            prgDoluluk = new ProgressBar();
            prgDoluluk.Location = new Point(250, 11);
            prgDoluluk.Size = new Size(300, 26);
            prgDoluluk.Minimum = 0;
            prgDoluluk.Maximum = 100;

            lblMesaj = new Label();
            lblMesaj.Location = new Point(570, 13);
            lblMesaj.Size = new Size(520, 25);
            lblMesaj.ForeColor = Color.DarkGreen;

            durum.Controls.Add(lblDoluluk);
            durum.Controls.Add(prgDoluluk);
            durum.Controls.Add(lblMesaj);
            return durum;
        }

        private TabControl SekmeleriOlustur()
        {
            sekmeler = new TabControl();
            sekmeler.Dock = DockStyle.Fill;
            sekmeler.SelectedIndexChanged += SekmeDegisti;

            // 1. sekme: içerideki araçlar
            TabPage tpIcerde = new TabPage("İçerideki Araçlar");
            dgvIcerde = TabloOlustur("Plaka", "Tür", "Giriş Zamanı", "Kalış Süresi", "Anlık Ücret");
            tpIcerde.Controls.Add(dgvIcerde);

            // 2. sekme: çıkış geçmişi
            TabPage tpGecmis = new TabPage("Çıkış Geçmişi");
            dgvGecmis = TabloOlustur("Plaka", "Tür", "Giriş", "Çıkış", "Süre", "Ücret");
            tpGecmis.Controls.Add(dgvGecmis);

            // 3. sekme: rapor ve istatistik
            tpRapor = new TabPage("Rapor ve İstatistik");

            TableLayoutPanel rt = new TableLayoutPanel();
            rt.Dock = DockStyle.Fill;
            rt.ColumnCount = 2;
            rt.RowCount = 2;
            rt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            rt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            rt.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            rt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel araclar = new FlowLayoutPanel();
            araclar.Dock = DockStyle.Fill;

            btnDemo = DugmeOlustur("Demo Verisi Yükle", 180);
            btnDemo.Click += BtnDemo_Click;
            btnRaporKaydet = DugmeOlustur("Raporu Kaydet (.txt)", 190);
            btnRaporKaydet.Click += BtnRaporKaydet_Click;
            btnSifirla = DugmeOlustur("Verileri Sıfırla", 160);
            btnSifirla.Click += BtnSifirla_Click;

            btnOop = DugmeOlustur("OOP Gösterimi", 160);
            btnOop.Click += BtnOop_Click;

            araclar.Controls.Add(btnDemo);
            araclar.Controls.Add(btnRaporKaydet);
            araclar.Controls.Add(btnSifirla);
            araclar.Controls.Add(btnOop);

            txtRapor = new TextBox();
            txtRapor.Dock = DockStyle.Fill;
            txtRapor.Multiline = true;
            txtRapor.ReadOnly = true;
            txtRapor.ScrollBars = ScrollBars.Vertical;
            txtRapor.Font = new Font("Consolas", 10F);
            txtRapor.BackColor = Color.White;

            dgvOzet = TabloOlustur("Araç Türü", "Çıkış Sayısı", "Toplam Gelir");

            rt.Controls.Add(araclar, 0, 0);
            rt.SetColumnSpan(araclar, 2);
            rt.Controls.Add(txtRapor, 0, 1);
            rt.Controls.Add(dgvOzet, 1, 1);
            tpRapor.Controls.Add(rt);

            sekmeler.TabPages.Add(tpIcerde);
            sekmeler.TabPages.Add(tpGecmis);
            sekmeler.TabPages.Add(tpRapor);
            sekmeler.TabPages.Add(SqlSekmesiOlustur());
            return sekmeler;
        }

        /// <summary>SQL Raporları sekmesi: SUM, AVG ve GROUP BY sorgularının sonuçları.</summary>
        private TabPage SqlSekmesiOlustur()
        {
            tpSql = new TabPage("SQL Raporları");

            TableLayoutPanel st = new TableLayoutPanel();
            st.Dock = DockStyle.Fill;
            st.ColumnCount = 2;
            st.RowCount = 3;
            st.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            st.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            st.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            st.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            st.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            FlowLayoutPanel ustSql = new FlowLayoutPanel();
            ustSql.Dock = DockStyle.Fill;

            btnSqlYenile = DugmeOlustur("Sorguları Çalıştır", 190);
            btnSqlYenile.Click += BtnSqlYenile_Click;

            lblSqlOzet = new Label();
            lblSqlOzet.AutoSize = true;
            lblSqlOzet.Margin = new Padding(16, 9, 0, 0);
            lblSqlOzet.Font = new Font("Consolas", 10.5F);
            lblSqlOzet.Text = "Sorguları çalıştırmak için düğmeye basın.";

            ustSql.Controls.Add(btnSqlYenile);
            ustSql.Controls.Add(lblSqlOzet);

            Label lblTurBaslik = new Label();
            lblTurBaslik.Text = "Araç türüne göre (SQL: GROUP BY tür)";
            lblTurBaslik.Dock = DockStyle.Fill;
            lblTurBaslik.TextAlign = ContentAlignment.MiddleLeft;
            lblTurBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            Label lblGunBaslik = new Label();
            lblGunBaslik.Text = "Günlük gelir (SQL: GROUP BY tarih)";
            lblGunBaslik.Dock = DockStyle.Fill;
            lblGunBaslik.TextAlign = ContentAlignment.MiddleLeft;
            lblGunBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvSqlTur = TabloOlustur("Araç Türü", "Çıkış Sayısı", "Toplam Gelir");
            dgvSqlGun = TabloOlustur("Tarih", "Çıkış Sayısı", "Toplam Gelir");

            st.Controls.Add(ustSql, 0, 0);
            st.SetColumnSpan(ustSql, 2);
            st.Controls.Add(lblTurBaslik, 0, 1);
            st.Controls.Add(lblGunBaslik, 1, 1);
            st.Controls.Add(dgvSqlTur, 0, 2);
            st.Controls.Add(dgvSqlGun, 1, 2);

            tpSql.Controls.Add(st);
            return tpSql;
        }

        private Button DugmeOlustur(string yazi, int genislik)
        {
            Button b = new Button();
            b.Text = yazi;
            b.Size = new Size(genislik, 34);
            b.UseVisualStyleBackColor = true;
            return b;
        }

        private DataGridView TabloOlustur(params string[] basliklar)
        {
            DataGridView d = new DataGridView();
            d.Dock = DockStyle.Fill;
            d.ReadOnly = true;
            d.AllowUserToAddRows = false;
            d.AllowUserToDeleteRows = false;
            d.AllowUserToResizeRows = false;
            d.MultiSelect = false;
            d.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            d.RowHeadersVisible = false;
            d.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            d.BackgroundColor = Color.White;
            foreach (string baslik in basliklar)
            {
                d.Columns.Add(baslik, baslik);
            }
            return d;
        }

        // =====================================================================
        //  OLAY YÖNETİCİLERİ (butonlar, zamanlayıcı)
        // =====================================================================

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                // Seçilen türe göre doğru alt sınıftan nesne üretilir; hepsi "Arac" olarak saklanır.
                Arac arac = AracFabrikasi.Olustur(cmbTur.SelectedItem.ToString(), txtPlaka.Text, simdi);
                yonetici.AracGirisi(arac);

                // Veritabanına da yaz (INSERT). Yazılamazsa bellekteki kaydı geri al.
                if (dbHazir)
                {
                    try
                    {
                        parkDeposu.GirisEkle(arac);
                    }
                    catch (Exception)
                    {
                        yonetici.Icerdekiler.Remove(arac);
                        throw;
                    }
                }

                Mesaj("Giriş yapıldı: " + arac.BilgiYazdir());
                txtPlaka.Clear();
                txtPlaka.Focus();

                GorunumuYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Giriş yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            if (dgvIcerde.CurrentRow == null)
            {
                MessageBox.Show("Önce 'İçerideki Araçlar' listesinden bir araç seçin.", "Araç seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string plaka = Convert.ToString(dgvIcerde.CurrentRow.Cells[0].Value);

            try
            {
                CikisKaydi k = yonetici.AracCikisi(plaka, simdi);

                // Veritabanında aracın kaydını güncelle (UPDATE: çıkış zamanı ve ücret)
                if (dbHazir)
                {
                    try
                    {
                        parkDeposu.CikisYap(k);
                    }
                    catch (Exception dbHata)
                    {
                        MessageBox.Show("Çıkış yapıldı ama veritabanına yazılamadı:\n" + dbHata.Message,
                            "Veritabanı hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                string fis = "Plaka          : " + k.Plaka + "\n" +
                             "Tür            : " + k.Tur + "\n" +
                             "Giriş          : " + k.GirisZamani.ToString("dd.MM.yyyy HH:mm") + "\n" +
                             "Çıkış          : " + k.CikisZamani.ToString("dd.MM.yyyy HH:mm") + "\n" +
                             "Kalış süresi   : " + Bicimlendirme.Sure(k.Sure) + "\n\n" +
                             "ÖDENECEK ÜCRET : " + k.Ucret.ToString("N2") + " TL";
                MessageBox.Show(fis, "Çıkış Fişi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Mesaj("Çıkış yapıldı: " + k.Plaka + " - " + k.Ucret.ToString("N2") + " TL");

                GecmisiYenile();
                GorunumuYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Çıkış yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ZamanlayiciTick(object sender, EventArgs e)
        {
            simdi = simdi.AddSeconds(hiz);
            GorunumuYenile();
        }

        private void CmbHiz_SelectedIndexChanged(object sender, EventArgs e)
        {
            hiz = hizDegerleri[cmbHiz.SelectedIndex];
        }

        private void BtnZaman_Click(object sender, EventArgs e)
        {
            zamanlayici.Enabled = !zamanlayici.Enabled;
            if (zamanlayici.Enabled)
            {
                btnZaman.Text = "Durdur";
            }
            else
            {
                btnZaman.Text = "Başlat";
            }
        }

        private void BtnSaatIleri_Click(object sender, EventArgs e)
        {
            simdi = simdi.AddHours(1);
            GorunumuYenile();
        }

        private void SekmeDegisti(object sender, EventArgs e)
        {
            GorunumuYenile();

            // SQL sekmesi açılınca sorgular otomatik çalışsın
            if (sekmeler.SelectedTab == tpSql)
            {
                SqlRaporunuYenile();
            }
        }

        private void BtnOop_Click(object sender, EventArgs e)
        {
            MessageBox.Show(OopGosterimi.Calistir(), "OOP Gösterimi: gizleme, ezme, aşırı yükleme, arayüz",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSqlYenile_Click(object sender, EventArgs e)
        {
            SqlRaporunuYenile();
        }

        /// <summary>SQL sorgularını (SUM, AVG, GROUP BY) çalıştırıp sonuçları tablolara yazar.</summary>
        private void SqlRaporunuYenile()
        {
            if (!dbHazir)
            {
                lblSqlOzet.Text = "Veritabanı bağlı değil (geçici mod), SQL raporu çalıştırılamaz.";
                return;
            }

            try
            {
                decimal toplam = parkDeposu.ToplamGelir();
                decimal ortalama = parkDeposu.OrtalamaUcret();
                lblSqlOzet.Text = "SUM(ucret) = " + toplam.ToString("N2") + " TL      AVG(ucret) = " + ortalama.ToString("N2") + " TL";

                dgvSqlTur.Rows.Clear();
                foreach (TurOzeti t in parkDeposu.TurBazliOzet())
                {
                    dgvSqlTur.Rows.Add(t.Tur, t.Adet, t.Gelir.ToString("N2") + " TL");
                }

                dgvSqlGun.Rows.Clear();
                foreach (GunlukGelir g in parkDeposu.GunlukGelirler())
                {
                    dgvSqlGun.Rows.Add(g.Tarih, g.Adet, g.Gelir.ToString("N2") + " TL");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL raporu çalıştırılamadı:\n" + ex.Message, "Veritabanı hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDemo_Click(object sender, EventArgs e)
        {
            DemoVerisiYukle();
        }

        private void BtnRaporKaydet_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Metin dosyası (*.txt)|*.txt";
            sfd.FileName = "otopark_raporu.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(sfd.FileName, yonetici.RaporOlustur(simdi), Encoding.UTF8);
                Mesaj("Rapor kaydedildi: " + sfd.FileName);
            }
        }

        private void BtnSifirla_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("İçerideki araçlar ve çıkış geçmişi silinecek. Emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                yonetici.Sifirla();

                if (dbHazir)
                {
                    try
                    {
                        parkDeposu.TumKayitlariSil();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veritabanındaki kayıtlar silinemedi:\n" + ex.Message, "Veritabanı hatası",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                GecmisiYenile();
                GorunumuYenile();
                Mesaj("Tüm veriler sıfırlandı.");
            }
        }

        // =====================================================================
        //  EKRANI GÜNCELLEME
        // =====================================================================

        private void GorunumuYenile()
        {
            lblSaat.Text = simdi.ToString("dd.MM.yyyy HH:mm:ss");
            IcerdekileriYenile();

            lblDoluluk.Text = "Doluluk: " + yonetici.Icerdekiler.Count + " / " + Kapasite +
                              "  (%" + yonetici.DolulukYuzdesi.ToString("N0") + ")";
            int yuzde = (int)Math.Round(yonetici.DolulukYuzdesi);
            if (yuzde > 100)
            {
                yuzde = 100;
            }
            prgDoluluk.Value = yuzde;

            if (sekmeler.SelectedTab == tpRapor)
            {
                string yeniRapor = yonetici.RaporOlustur(simdi);
                if (txtRapor.Text != yeniRapor)
                {
                    txtRapor.Text = yeniRapor;
                }
                OzetiYenile();
            }
        }

        private void IcerdekileriYenile()
        {
            List<Arac> liste = yonetici.Icerdekiler;

            // Liste değiştiyse (giriş/çıkış) tabloyu baştan kur; değişmediyse sadece süre ve ücret hücrelerini güncelle.
            bool yenidenKur = dgvIcerde.Rows.Count != liste.Count;
            if (!yenidenKur)
            {
                for (int i = 0; i < liste.Count; i++)
                {
                    if (Convert.ToString(dgvIcerde.Rows[i].Cells[0].Value) != liste[i].Plaka)
                    {
                        yenidenKur = true;
                        break;
                    }
                }
            }

            if (yenidenKur)
            {
                dgvIcerde.Rows.Clear();
                foreach (Arac a in liste)
                {
                    dgvIcerde.Rows.Add(a.Plaka, a.TurAdi, a.GirisZamani.ToString("dd.MM.yyyy HH:mm"), "", "");
                }
            }

            for (int i = 0; i < liste.Count; i++)
            {
                TimeSpan sure = liste[i].KalisSuresi(simdi);
                dgvIcerde.Rows[i].Cells[3].Value = Bicimlendirme.Sure(sure);
                dgvIcerde.Rows[i].Cells[4].Value = liste[i].UcretHesapla(sure).ToString("N2") + " TL";
            }
        }

        private void GecmisiYenile()
        {
            dgvGecmis.Rows.Clear();

            // En son çıkan araç en üstte görünsün diye sondan başa doğru dolaşıyoruz.
            for (int i = yonetici.Gecmis.Count - 1; i >= 0; i--)
            {
                CikisKaydi k = yonetici.Gecmis[i];
                dgvGecmis.Rows.Add(k.Plaka, k.Tur,
                    k.GirisZamani.ToString("dd.MM.yyyy HH:mm"),
                    k.CikisZamani.ToString("dd.MM.yyyy HH:mm"),
                    Bicimlendirme.Sure(k.Sure),
                    k.Ucret.ToString("N2") + " TL");
            }
        }

        private void Mesaj(string metin)
        {
            lblMesaj.Text = metin;
        }

        /// <summary>Rapor sekmesindeki tür bazlı özet tablosunu günceller (kaç araç çıktı, ne kadar gelir).</summary>
        private void OzetiYenile()
        {
            List<TurOzeti> ozet = yonetici.TurBazliOzet();

            if (dgvOzet.Rows.Count != ozet.Count)
            {
                dgvOzet.Rows.Clear();
                foreach (TurOzeti t in ozet)
                {
                    dgvOzet.Rows.Add("", "", "");
                }
            }

            for (int i = 0; i < ozet.Count; i++)
            {
                dgvOzet.Rows[i].Cells[0].Value = ozet[i].Tur;
                dgvOzet.Rows[i].Cells[1].Value = ozet[i].Adet;
                dgvOzet.Rows[i].Cells[2].Value = ozet[i].Gelir.ToString("N2") + " TL";
            }
        }

        // =====================================================================
        //  VERİTABANI İŞLEMLERİ VE DEMO VERİSİ
        // =====================================================================

        /// <summary>Açılışta PostgreSQL'e bağlanır; tarifeleri ve park kayıtlarını veritabanından yükler.</summary>
        private void VeriyiYukle()
        {
            try
            {
                VeritabaniBaglantisi.TablolariHazirla();
                Tarifeler.Yukle(new AracTuruDeposu().TarifeleriGetir());

                List<Arac> icerde = parkDeposu.IcerdekileriGetir();
                List<CikisKaydi> gecmis = parkDeposu.GecmisiGetir();
                yonetici.GeriYukle(icerde, gecmis);

                // Simülasyon saati, kayıtlı en son zamandan geriye gitmesin.
                foreach (Arac a in icerde)
                {
                    if (a.GirisZamani > simdi)
                    {
                        simdi = a.GirisZamani;
                    }
                }
                foreach (CikisKaydi k in gecmis)
                {
                    if (k.CikisZamani > simdi)
                    {
                        simdi = k.CikisZamani;
                    }
                }

                dbHazir = true;
                Text = "Otopark Yönetim Sistemi  [PostgreSQL bağlı]";
                Mesaj("Veritabanına bağlanıldı.");
            }
            catch (Exception ex)
            {
                dbHazir = false;
                Text = "Otopark Yönetim Sistemi  [GEÇİCİ MOD: veritabanı yok]";
                MessageBox.Show("Veritabanına bağlanılamadı:\n\n" + ex.Message + "\n\n" +
                    "Kontrol edin:\n" +
                    "1) PostgreSQL servisi çalışıyor mu?\n" +
                    "2) DBeaver'da 'otopark' veritabanı oluşturuldu mu?\n" +
                    "3) Data/VeritabaniBaglantisi.cs dosyasındaki kullanıcı adı, şifre ve veritabanı adı doğru mu?\n\n" +
                    "Uygulama geçici modda açılacak; kayıtlar saklanmayacak.",
                    "Veritabanı bağlantısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Sunum ve rapor ekran görüntüleri için örnek veri: 6 çıkış yapmış, 4 içeride araç.</summary>
        private void DemoVerisiYukle()
        {
            yonetici.Sifirla();

            // Her satır: tür, plaka, kaç dakika önce girdi, kaç dakika kaldı (-1 = hâlâ içeride)
            string[] turler = { "Otomobil", "Otomobil", "Motosiklet", "Minibüs", "Elektrikli Otomobil", "Otomobil",
                                "Otomobil", "Motosiklet", "Minibüs", "Elektrikli Otomobil" };
            string[] plakalar = { "43 ABC 123", "42 KLM 456", "34 MTR 11", "06 MNB 789", "35 EVR 2026", "26 ESK 99",
                                  "16 BRS 321", "01 ADN 77", "34 IST 345", "41 KCL 888" };
            int[] girisOnce = { 300, 480, 200, 400, 90, 600, 130, 45, 260, 20 };
            int[] kalis = { 150, 480, 95, 250, 60, 10, -1, -1, -1, -1 };

            try
            {
                if (dbHazir)
                {
                    parkDeposu.TumKayitlariSil();
                }

                for (int i = 0; i < turler.Length; i++)
                {
                    DateTime giris = simdi.AddMinutes(-girisOnce[i]);
                    Arac arac = AracFabrikasi.Olustur(turler[i], plakalar[i], giris);
                    yonetici.AracGirisi(arac);

                    if (dbHazir)
                    {
                        parkDeposu.GirisEkle(arac);
                    }

                    if (kalis[i] >= 0)
                    {
                        CikisKaydi k = yonetici.AracCikisi(arac.Plaka, giris.AddMinutes(kalis[i]));

                        if (dbHazir)
                        {
                            parkDeposu.CikisYap(k);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Demo verisi yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            GecmisiYenile();
            GorunumuYenile();
            Mesaj("Demo verisi yüklendi.");
        }
    }
}
