using System;
using System.Drawing;
using System.Windows.Forms;
using BerberOtomasyonu.BL;
using BerberOtomasyonu.Entities;

namespace BerberOtomasyonu
{
    public class AnaForm : Form
    {
        MusteriBL musteriBL = new MusteriBL();
        UstaBL ustaBL = new UstaBL();
        HizmetBL hizmetBL = new HizmetBL();
        RandevuBL randevuBL = new RandevuBL();

        Color ColorPrimary = Color.FromArgb(44, 62, 80);    
        Color ColorSuccess = Color.FromArgb(46, 204, 113); 
        Color ColorWarning = Color.FromArgb(230, 126, 34); 
        Color ColorDanger = Color.FromArgb(231, 76, 60);   
        Color ColorInfo = Color.FromArgb(52, 152, 219);    
        Color ColorBackground = Color.FromArgb(236, 240, 241); 

        TabControl tabControl = new TabControl();

        public AnaForm()
        {
            this.Text = "Berber Dükkanı Otomasyonu";
            this.Size = new Size(1150, 750); 
            this.MinimumSize = new Size(1000, 650); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorBackground;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Controls.Add(tabControl);

            SetupMusteriTab();
            SetupUstaTab();
            SetupHizmetTab();
            SetupRandevuTab();
        }
        
        private void BindResponsiveResize(TabPage tab, Panel card, DataGridView dgv)
        {
            tab.Resize += (s, e) => {
                card.Width = tab.ClientSize.Width - 40;
                dgv.Width = tab.ClientSize.Width - 40;
                dgv.Height = tab.ClientSize.Height - 200;
            };
        }

        private void StyleFlatButton(Button btn, Color baseColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = baseColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;

            btn.MouseEnter += (s, e) => { btn.BackColor = Color.FromArgb(Math.Max(0, baseColor.R - 20), Math.Max(0, baseColor.G - 20), Math.Max(0, baseColor.B - 20)); };
            btn.MouseLeave += (s, e) => { btn.BackColor = baseColor; };
        }

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.Font = new Font("Segoe UI", 9F);
            
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.DataBindingComplete += (s, e) => {
                if (dgv.Columns.Count > 0) {
                    dgv.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells; 
                }
            };

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorPrimary;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 40;

            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.RowTemplate.Height = 35;
        }

        private void HataYakala(Action islem)
        {
            try { islem(); }
            catch (FormatException) { MessageBox.Show("Giriş Format Hatası:\nLütfen ID, Fiyat veya Süre gibi alanlara sadece sayısal değerler girin.", "Sistem Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Sistemsel Operasyon Hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private bool IdKontrolEt(TextBox txt)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                MessageBox.Show("Operasyon Başarısız:\nLütfen işlem yapmak istediğiniz kaydın numarasını sol baştaki 'ID' kutusuna yazın!", "Eksik Bilgi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void SetupMusteriTab()
        {
            TabPage tab = new TabPage("  MÜŞTERİ YÖNETİMİ  ");
            tab.BackColor = ColorBackground;

            Panel inputCard = new Panel() { Location = new Point(20, 20), Width = 1090, Height = 140, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            inputCard.Controls.Add(new Label() { Text = "MÜŞTERİ VERİ KAYIT VE GÜNCELLEME MERKEZİ", Location = new Point(20, 10), Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular), AutoSize = true, ForeColor = ColorPrimary });

            inputCard.Controls.Add(new Label() { Text = "ID (Seçim)", Location = new Point(20, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F), ForeColor = Color.Crimson });
            inputCard.Controls.Add(new Label() { Text = "Müşteri Adı", Location = new Point(170, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Müşteri Soyadı", Location = new Point(370, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Telefon Numarası", Location = new Point(570, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });

            TextBox txtId = new TextBox() { Location = new Point(20, 70), Width = 120, Font = new Font("Segoe UI", 10F) };
            TextBox txtAd = new TextBox() { Location = new Point(170, 70), Width = 170, Font = new Font("Segoe UI", 10F) };
            TextBox txtSoyad = new TextBox() { Location = new Point(370, 70), Width = 170, Font = new Font("Segoe UI", 10F) };
            TextBox txtTel = new TextBox() { Location = new Point(570, 70), Width = 190, Font = new Font("Segoe UI", 10F) };

            Button btnEkle = new Button() { Location = new Point(810, 15), Text = "+ Yeni Müşteri Kaydet", Width = 250, Height = 32 };
            Button btnGuncelle = new Button() { Location = new Point(810, 52), Text = "Seçili Bilgileri Güncelle", Width = 250, Height = 32 };
            Button btnSil = new Button() { Location = new Point(810, 90), Text = "Müşteriyi Sil", Width = 120, Height = 32 };
            Button btnYenile = new Button() { Location = new Point(940, 90), Text = "Tabloyu Yenile", Width = 120, Height = 32 };

            StyleFlatButton(btnEkle, ColorSuccess); StyleFlatButton(btnGuncelle, ColorWarning); StyleFlatButton(btnSil, ColorDanger); StyleFlatButton(btnYenile, ColorInfo);
            inputCard.Controls.AddRange(new Control[] { txtId, txtAd, txtSoyad, txtTel, btnEkle, btnGuncelle, btnSil, btnYenile });
            tab.Controls.Add(inputCard);

            DataGridView dgv = new DataGridView() { Location = new Point(20, 180), Width = 1090, Height = 490 };
            StyleDataGridView(dgv); tab.Controls.Add(dgv);

            BindResponsiveResize(tab, inputCard, dgv); 

            try { dgv.DataSource = musteriBL.MusteriListele(); } catch { }

            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0) {
                    DataGridViewRow row = dgv.Rows[e.RowIndex];
                    txtId.Text = row.Cells["MusteriID"].Value?.ToString();
                    txtAd.Text = row.Cells["Ad"].Value?.ToString();
                    txtSoyad.Text = row.Cells["Soyad"].Value?.ToString();
                    txtTel.Text = row.Cells["Telefon"].Value?.ToString();
                }
            };

            btnEkle.Click += (s, e) => HataYakala(() => { musteriBL.MusteriEkle(new Musteri { Ad = txtAd.Text, Soyad = txtSoyad.Text, Telefon = txtTel.Text }); dgv.DataSource = musteriBL.MusteriListele(); txtAd.Clear(); txtSoyad.Clear(); txtTel.Clear(); });
            btnGuncelle.Click += (s, e) => HataYakala(() => { if(IdKontrolEt(txtId)) { musteriBL.MusteriGuncelle(new Musteri { MusteriID = Convert.ToInt32(txtId.Text), Ad = txtAd.Text, Soyad = txtSoyad.Text, Telefon = txtTel.Text }); dgv.DataSource = musteriBL.MusteriListele(); } });
            btnSil.Click += (s, e) => HataYakala(() => { if(IdKontrolEt(txtId)) { musteriBL.MusteriSil(Convert.ToInt32(txtId.Text)); dgv.DataSource = musteriBL.MusteriListele(); txtId.Clear(); } });
            btnYenile.Click += (s, e) => { dgv.DataSource = musteriBL.MusteriListele(); };

            tabControl.TabPages.Add(tab);
        }

        private void SetupUstaTab()
        {
            TabPage tab = new TabPage("  USTA VE PERSONEL PLANI  ");
            tab.BackColor = ColorBackground;

            Panel inputCard = new Panel() { Location = new Point(20, 20), Width = 1090, Height = 140, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            inputCard.Controls.Add(new Label() { Text = "STAFF / PERSONEL YÖNETİM PANELİ", Location = new Point(20, 10), Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular), AutoSize = true, ForeColor = ColorPrimary });

            inputCard.Controls.Add(new Label() { Text = "ID (Seçim)", Location = new Point(20, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F), ForeColor = Color.Crimson });
            inputCard.Controls.Add(new Label() { Text = "Usta Adı", Location = new Point(170, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Usta Soyadı", Location = new Point(370, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Uzmanlık / Kıdem Tanımı", Location = new Point(570, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });

            TextBox txtId = new TextBox() { Location = new Point(20, 70), Width = 120, Font = new Font("Segoe UI", 10F) };
            TextBox txtAd = new TextBox() { Location = new Point(170, 70), Width = 170, Font = new Font("Segoe UI", 10F) };
            TextBox txtSoyad = new TextBox() { Location = new Point(370, 70), Width = 170, Font = new Font("Segoe UI", 10F) };
            TextBox txtUzmanlik = new TextBox() { Location = new Point(570, 70), Width = 210, Font = new Font("Segoe UI", 10F) };

            Button btnEkle = new Button() { Location = new Point(810, 15), Text = "+ Yeni Personel Ekle", Width = 250, Height = 32 };
            Button btnGuncelle = new Button() { Location = new Point(810, 52), Text = "Kıdem / Uzmanlık Güncelle", Width = 250, Height = 32 };
            Button btnSil = new Button() { Location = new Point(810, 90), Text = "Personeli Sil", Width = 120, Height = 32 };
            Button btnYenile = new Button() { Location = new Point(940, 90), Text = "Tabloyu Yenile", Width = 120, Height = 32 };

            StyleFlatButton(btnEkle, ColorSuccess); StyleFlatButton(btnGuncelle, ColorWarning); StyleFlatButton(btnSil, ColorDanger); StyleFlatButton(btnYenile, ColorInfo);
            inputCard.Controls.AddRange(new Control[] { txtId, txtAd, txtSoyad, txtUzmanlik, btnEkle, btnGuncelle, btnSil, btnYenile });
            tab.Controls.Add(inputCard);

            DataGridView dgv = new DataGridView() { Location = new Point(20, 180), Width = 1090, Height = 490 };
            StyleDataGridView(dgv); tab.Controls.Add(dgv);

            BindResponsiveResize(tab, inputCard, dgv); 

            try { dgv.DataSource = ustaBL.UstaListele(); } catch { }

            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0) {
                    DataGridViewRow row = dgv.Rows[e.RowIndex];
                    txtId.Text = row.Cells["UstaID"].Value?.ToString();
                    txtAd.Text = row.Cells["Ad"].Value?.ToString();
                    txtSoyad.Text = row.Cells["Soyad"].Value?.ToString();
                    txtUzmanlik.Text = row.Cells["Uzmanlik"].Value?.ToString();
                }
            };

            btnEkle.Click += (s, e) => HataYakala(() => { ustaBL.UstaEkle(new Usta { Ad = txtAd.Text, Soyad = txtSoyad.Text, Uzmanlik = txtUzmanlik.Text }); dgv.DataSource = ustaBL.UstaListele(); txtAd.Clear(); txtSoyad.Clear(); txtUzmanlik.Clear(); });
            btnGuncelle.Click += (s, e) => HataYakala(() => { if(IdKontrolEt(txtId)) { ustaBL.UstaGuncelle(new Usta { UstaID = Convert.ToInt32(txtId.Text), Ad = txtAd.Text, Soyad = txtSoyad.Text, Uzmanlik = txtUzmanlik.Text }); dgv.DataSource = ustaBL.UstaListele(); } });
            btnSil.Click += (s, e) => HataYakala(() => { if(IdKontrolEt(txtId)) { ustaBL.UstaSil(Convert.ToInt32(txtId.Text)); dgv.DataSource = ustaBL.UstaListele(); txtId.Clear(); } });
            btnYenile.Click += (s, e) => { dgv.DataSource = ustaBL.UstaListele(); };

            tabControl.TabPages.Add(tab);
        }

        private void SetupHizmetTab()
        {
            TabPage tab = new TabPage("  FİYAT VE TARİFE LİSTESİ  ");
            tab.BackColor = ColorBackground;

            Panel inputCard = new Panel() { Location = new Point(20, 20), Width = 1090, Height = 140, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            inputCard.Controls.Add(new Label() { Text = "HİZMET TİPLERİ, MENÜ VE FİYATLANDIRMA POLİTİKASI", Location = new Point(20, 10), Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular), AutoSize = true, ForeColor = ColorPrimary });

            inputCard.Controls.Add(new Label() { Text = "ID (Seçim)", Location = new Point(20, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F), ForeColor = Color.Crimson });
            inputCard.Controls.Add(new Label() { Text = "Tıraş İşlemi / Hizmet Adı", Location = new Point(170, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Tarife Fiyatı (₺)", Location = new Point(500, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Tahmini İşlem Süresi (Dakika)", Location = new Point(650, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });

            TextBox txtId = new TextBox() { Location = new Point(20, 70), Width = 120, Font = new Font("Segoe UI", 10F) };
            TextBox txtAd = new TextBox() { Location = new Point(170, 70), Width = 300, Font = new Font("Segoe UI", 10F) };
            TextBox txtFiyat = new TextBox() { Location = new Point(500, 70), Width = 120, Font = new Font("Segoe UI", 10F) };
            TextBox txtSure = new TextBox() { Location = new Point(650, 70), Width = 130, Font = new Font("Segoe UI", 10F) };

            Button btnEkle = new Button() { Location = new Point(810, 15), Text = "+ Yeni Hizmet Türü Tanımla", Width = 250, Height = 32 };
            Button btnGuncelle = new Button() { Location = new Point(810, 52), Text = "Fiyat / Süre Verisini Güncelle", Width = 250, Height = 32 };
            Button btnSil = new Button() { Location = new Point(810, 90), Text = "Tarifeden Kaldır", Width = 120, Height = 32 };
            Button btnYenile = new Button() { Location = new Point(940, 90), Text = "Tabloyu Yenile", Width = 120, Height = 32 };

            StyleFlatButton(btnEkle, ColorSuccess); StyleFlatButton(btnGuncelle, ColorWarning); StyleFlatButton(btnSil, ColorDanger); StyleFlatButton(btnYenile, ColorInfo);
            inputCard.Controls.AddRange(new Control[] { txtId, txtAd, txtFiyat, txtSure, btnEkle, btnGuncelle, btnSil, btnYenile });
            tab.Controls.Add(inputCard);

            DataGridView dgv = new DataGridView() { Location = new Point(20, 180), Width = 1090, Height = 490 };
            StyleDataGridView(dgv); tab.Controls.Add(dgv);

            BindResponsiveResize(tab, inputCard, dgv); 

            try { dgv.DataSource = hizmetBL.HizmetListele(); } catch { }

            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0) {
                    DataGridViewRow row = dgv.Rows[e.RowIndex];
                    txtId.Text = row.Cells["HizmetID"].Value?.ToString();
                    txtAd.Text = row.Cells["HizmetAdi"].Value?.ToString();
                    txtFiyat.Text = row.Cells["Fiyat"].Value?.ToString();
                    txtSure.Text = row.Cells["TahminiSureDk"].Value?.ToString();
                }
            };

            btnEkle.Click += (s, e) => HataYakala(() => { string f = txtFiyat.Text.Replace(",", "."); hizmetBL.HizmetEkle(new Hizmet { HizmetAdi = txtAd.Text, Fiyat = Convert.ToDecimal(f, System.Globalization.CultureInfo.InvariantCulture), TahminiSureDk = Convert.ToInt32(txtSure.Text) }); dgv.DataSource = hizmetBL.HizmetListele(); txtAd.Clear(); txtFiyat.Clear(); txtSure.Clear(); });
            btnGuncelle.Click += (s, e) => HataYakala(() => { if(IdKontrolEt(txtId)) { string f = txtFiyat.Text.Replace(",", "."); hizmetBL.HizmetGuncelle(new Hizmet { HizmetID = Convert.ToInt32(txtId.Text), HizmetAdi = txtAd.Text, Fiyat = Convert.ToDecimal(f, System.Globalization.CultureInfo.InvariantCulture), TahminiSureDk = Convert.ToInt32(txtSure.Text) }); dgv.DataSource = hizmetBL.HizmetListele(); } });
            btnSil.Click += (s, e) => HataYakala(() => { if(IdKontrolEt(txtId)) { hizmetBL.HizmetSil(Convert.ToInt32(txtId.Text)); dgv.DataSource = hizmetBL.HizmetListele(); txtId.Clear(); } });
            btnYenile.Click += (s, e) => { dgv.DataSource = hizmetBL.HizmetListele(); };

            tabControl.TabPages.Add(tab);
        }

        private void SetupRandevuTab()
        {
            TabPage tab = new TabPage("  RANDEVU KABUL MERKEZİ  ");
            tab.BackColor = ColorBackground;

            Panel inputCard = new Panel() { Location = new Point(20, 20), Width = 1090, Height = 140, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            inputCard.Controls.Add(new Label() { Text = "MÜŞTERİ RANDEVU VE REZERVASYON OPERASYONLARI", Location = new Point(20, 10), Font = new Font("Segoe UI Semibold", 12F, FontStyle.Regular), AutoSize = true, ForeColor = ColorPrimary });

            inputCard.Controls.Add(new Label() { Text = "No (Güncelle)", Location = new Point(20, 45), AutoSize = true, Font = new Font("Segoe UI", 9F), ForeColor = Color.Gray });
            inputCard.Controls.Add(new Label() { Text = "Randevu Sahibi Müşteri", Location = new Point(130, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Görevli Berber Usta", Location = new Point(300, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Uygulanacak İşlem", Location = new Point(470, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });
            inputCard.Controls.Add(new Label() { Text = "Randevu Tarihi ve Saati", Location = new Point(640, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F), ForeColor = ColorPrimary });
            inputCard.Controls.Add(new Label() { Text = "Mevcut Durum", Location = new Point(860, 45), AutoSize = true, Font = new Font("Segoe UI Semibold", 9F) });

            TextBox txtId = new TextBox() { Location = new Point(20, 70), Width = 90, Font = new Font("Segoe UI", 10F) };
            ComboBox cmbMusteri = new ComboBox() { Location = new Point(130, 70), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            ComboBox cmbUsta = new ComboBox() { Location = new Point(300, 70), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            ComboBox cmbHizmet = new ComboBox() { Location = new Point(470, 70), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            DateTimePicker dtpTarih = new DateTimePicker() { Location = new Point(640, 70), Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm", ShowUpDown = true };
            dtpTarih.MinDate = DateTime.Now;

            ComboBox cmbDurum = new ComboBox() { Location = new Point(860, 70), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDurum.Items.AddRange(new string[] { "Beklemede", "Tamamlandi", "Iptal" });
            cmbDurum.SelectedIndex = 0;

            Button btnEkle = new Button() { Location = new Point(20, 105), Text = "✓ REZERVASYONU KAYDET", Width = 260, Height = 28 };
            Button btnGuncelle = new Button() { Location = new Point(295, 105), Text = "⚡ RANDEVU DURUMUNU GÜNCELLE", Width = 440, Height = 28 };
            Button btnYenile = new Button() { Location = new Point(745, 105), Text = "⟳ LİSTEYİ TAZELE", Width = 250, Height = 28 };

            StyleFlatButton(btnEkle, ColorSuccess); StyleFlatButton(btnGuncelle, ColorWarning); StyleFlatButton(btnYenile, ColorInfo);
            inputCard.Controls.AddRange(new Control[] { txtId, cmbMusteri, cmbUsta, cmbHizmet, dtpTarih, cmbDurum, btnEkle, btnGuncelle, btnYenile });
            tab.Controls.Add(inputCard);

            DataGridView dgv = new DataGridView() { Location = new Point(20, 180), Width = 1090, Height = 490 };
            StyleDataGridView(dgv); tab.Controls.Add(dgv);

            BindResponsiveResize(tab, inputCard, dgv); 

            Action YenileKutular = () => {
                HataYakala(() => {
                    cmbMusteri.DataSource = musteriBL.MusteriListele(); cmbMusteri.DisplayMember = "Ad"; cmbMusteri.ValueMember = "MusteriID";
                    cmbUsta.DataSource = ustaBL.UstaListele(); cmbUsta.DisplayMember = "Ad"; cmbUsta.ValueMember = "UstaID";
                    cmbHizmet.DataSource = hizmetBL.HizmetListele(); cmbHizmet.DisplayMember = "HizmetAdi"; cmbHizmet.ValueMember = "HizmetID";
                });
            };

            YenileKutular();
            try { dgv.DataSource = randevuBL.RandevuListele(); } catch { }

            tabControl.SelectedIndexChanged += (s, e) => { if(tabControl.SelectedIndex == 3) YenileKutular(); };

            dgv.CellClick += (s, e) => {
                if (e.RowIndex >= 0) {
                    DataGridViewRow row = dgv.Rows[e.RowIndex];
                    txtId.Text = row.Cells["RandevuID"].Value?.ToString();
                    cmbMusteri.SelectedValue = row.Cells["MusteriID"].Value;
                    cmbUsta.SelectedValue = row.Cells["UstaID"].Value;
                    cmbHizmet.SelectedValue = row.Cells["HizmetID"].Value;
                    dtpTarih.Value = Convert.ToDateTime(row.Cells["RandevuTarihSaat"].Value);
                    cmbDurum.Text = row.Cells["Durum"].Value?.ToString();
                }
            };

            btnEkle.Click += (s, e) => HataYakala(() => { randevuBL.RandevuEkle(new Randevu { MusteriID = Convert.ToInt32(cmbMusteri.SelectedValue), UstaID = Convert.ToInt32(cmbUsta.SelectedValue), HizmetID = Convert.ToInt32(cmbHizmet.SelectedValue), RandevuTarihSaat = dtpTarih.Value, Durum = "Beklemede" }); dgv.DataSource = randevuBL.RandevuListele(); });
            btnGuncelle.Click += (s, e) => HataYakala(() => { if(IdKontrolEt(txtId)) { randevuBL.RandevuGuncelle(new Randevu { RandevuID = Convert.ToInt32(txtId.Text), MusteriID = Convert.ToInt32(cmbMusteri.SelectedValue), UstaID = Convert.ToInt32(cmbUsta.SelectedValue), HizmetID = Convert.ToInt32(cmbHizmet.SelectedValue), RandevuTarihSaat = dtpTarih.Value, Durum = cmbDurum.SelectedItem.ToString() }); dgv.DataSource = randevuBL.RandevuListele(); } });
            btnYenile.Click += (s, e) => { dgv.DataSource = randevuBL.RandevuListele(); };

            tabControl.TabPages.Add(tab);
        }
    }
}