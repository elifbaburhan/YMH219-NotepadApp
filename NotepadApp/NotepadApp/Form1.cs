using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotYoneticisi _yonetici = new NotYoneticisi();
        private Guid? _seciliNotId = null;

        private MenuStrip _menuStrip = null!;
        private ListBox _lstNotlar = null!;
        private TextBox _txtBaslik = null!;
        private RichTextBox _rtbIcerik = null!;
        private Label _lblTarihBilgi = null!;
        private Label _lblDurum = null!;

        private Button _btnYeni = null!;
        private Button _btnEkle = null!;
        private Button _btnDuzenle = null!;
        private Button _btnSil = null!;
        private Button _btnTxtAktar = null!;
        private Button _btnKaydet = null!;

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            UygulamaAcilisindaYukle();
        }

        private void BuildUi()
        {
            Text = "YMH219 - Not Defteri Uygulaması";
            ClientSize = new Size(820, 520);
            MinimumSize = new Size(720, 460);
            StartPosition = FormStartPosition.CenterScreen;

            // Üst Menü
            _menuStrip = new MenuStrip();
            var mnuDosya = new ToolStripMenuItem("Dosya");
            var mnuKaydet = new ToolStripMenuItem("JSON Kaydet", null, (_, _) => ManuelJsonKaydet());
            var mnuYukle = new ToolStripMenuItem("JSON Yükle", null, (_, _) => ManuelJsonYukle());
            var mnuTxtAktar = new ToolStripMenuItem("Seçili Notu TXT Aktar", null, (_, _) => SeciliNotuTxtAktar());
            var mnuCikis = new ToolStripMenuItem("Çıkış", null, (_, _) => Close());
            mnuDosya.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuKaydet, mnuYukle, new ToolStripSeparator(), mnuTxtAktar, new ToolStripSeparator(), mnuCikis
            });
            _menuStrip.Items.Add(mnuDosya);
            MainMenuStrip = _menuStrip;
            Controls.Add(_menuStrip);

            // Sol Liste (Notlar)
            var lblListe = new Label
            {
                Text = "Kayıtlı Notlar:",
                Location = new Point(14, 34),
                Size = new Size(250, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _lstNotlar = new ListBox
            {
                Location = new Point(14, 58),
                Size = new Size(265, 390),
                Font = new Font("Segoe UI", 10f),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            _lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;

            // Sağ Düzenleme Alanı
            var lblBaslik = new Label
            {
                Text = "Başlık:",
                Location = new Point(295, 34),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _txtBaslik = new TextBox
            {
                Location = new Point(295, 58),
                Size = new Size(509, 28),
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "Not başlığını girin...",
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var lblIcerik = new Label
            {
                Text = "İçerik:",
                Location = new Point(295, 94),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _rtbIcerik = new RichTextBox
            {
                Location = new Point(295, 118),
                Size = new Size(509, 266),
                Font = new Font("Segoe UI", 10.5f),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            _lblTarihBilgi = new Label
            {
                Text = "Oluşturma: - | Son Düzenleme: -",
                Location = new Point(295, 390),
                Size = new Size(509, 20),
                ForeColor = Color.DimGray,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            // Butonlar
            _btnYeni = new Button { Text = "Yeni Form", Location = new Point(295, 416), Size = new Size(78, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            _btnEkle = new Button { Text = "Ekle", Location = new Point(379, 416), Size = new Size(74, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            _btnDuzenle = new Button { Text = "Düzenle", Location = new Point(459, 416), Size = new Size(80, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            _btnSil = new Button { Text = "Sil", Location = new Point(545, 416), Size = new Size(68, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            _btnTxtAktar = new Button { Text = "TXT Aktar", Location = new Point(619, 416), Size = new Size(92, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            _btnKaydet = new Button { Text = "Kaydet", Location = new Point(717, 416), Size = new Size(87, 32), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };

            _btnYeni.Click += (_, _) => AlanlariTemizle();
            _btnEkle.Click += (_, _) => NotEkleIslem();
            _btnDuzenle.Click += (_, _) => NotDuzenleIslem();
            _btnSil.Click += (_, _) => NotSilIslem();
            _btnTxtAktar.Click += (_, _) => SeciliNotuTxtAktar();
            _btnKaydet.Click += (_, _) => ManuelJsonKaydet();

            // Alt Durum Çubuğu
            _lblDurum = new Label
            {
                Text = "Hazır",
                Location = new Point(14, 462),
                Size = new Size(790, 36),
                ForeColor = Color.Navy,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            Controls.AddRange(new Control[]
            {
                lblListe, _lstNotlar,
                lblBaslik, _txtBaslik,
                lblIcerik, _rtbIcerik,
                _lblTarihBilgi,
                _btnYeni, _btnEkle, _btnDuzenle, _btnSil, _btnTxtAktar, _btnKaydet,
                _lblDurum
            });

            FormClosing += Form1_FormClosing;
        }

        private void UygulamaAcilisindaYukle()
        {
            try
            {
                string bilgi = _yonetici.JsonYukle();
                ListeyiYenile();
                _lblDurum.Text = bilgi;
                _lblDurum.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                ListeyiYenile();
                _lblDurum.Text = $"Yükleme hatası: {ex.Message}";
                _lblDurum.ForeColor = Color.Firebrick;
                MessageBox.Show(
                    $"{ex.Message}\n\nYeni boş not listesi ile devam edilecek.",
                    "Kayıt Dosyası Uyarısı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ListeyiYenile(Guid? secilecekId = null)
        {
            _lstNotlar.SelectedIndexChanged -= LstNotlar_SelectedIndexChanged;
            _lstNotlar.Items.Clear();

            foreach (Not n in _yonetici.Notlar)
            {
                _lstNotlar.Items.Add(n);
            }

            if (secilecekId.HasValue)
            {
                for (int i = 0; i < _lstNotlar.Items.Count; i++)
                {
                    if (_lstNotlar.Items[i] is Not item && item.Id == secilecekId.Value)
                    {
                        _lstNotlar.SelectedIndex = i;
                        _seciliNotId = item.Id;
                        TarihEtiketiniGuncelle(item);
                        break;
                    }
                }
            }

            _lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            ButonDurumlariniGuncelle();
        }

        private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_lstNotlar.SelectedItem is Not secili)
            {
                _seciliNotId = secili.Id;
                _txtBaslik.Text = secili.Baslik;
                _rtbIcerik.Text = secili.Icerik;
                TarihEtiketiniGuncelle(secili);
            }
            else
            {
                _seciliNotId = null;
                TarihEtiketiniGuncelle(null);
            }

            ButonDurumlariniGuncelle();
        }

        private void NotEkleIslem()
        {
            if (!GirdiGecerliMi(out string baslik, out string icerik))
                return;

            Not eklenen = _yonetici.NotEkle(baslik, icerik);
            ListeyiYenile(eklenen.Id);
            OtomatikJsonKaydet("Not eklendi ve JSON dosyasına kaydedildi.");
        }

        private void NotDuzenleIslem()
        {
            if (!_seciliNotId.HasValue)
            {
                MessageBox.Show("Lütfen düzenlemek için listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!GirdiGecerliMi(out string baslik, out string icerik))
                return;

            if (_yonetici.NotDuzenle(_seciliNotId.Value, baslik, icerik))
            {
                ListeyiYenile(_seciliNotId.Value);
                OtomatikJsonKaydet("Not güncellendi ve JSON dosyasına kaydedildi.");
            }
        }

        private void NotSilIslem()
        {
            if (!_seciliNotId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili notu silmek istediğinize emin misiniz?",
                "Not Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            if (_yonetici.NotSil(_seciliNotId.Value))
            {
                AlanlariTemizle();
                ListeyiYenile();
                OtomatikJsonKaydet("Not silindi ve JSON dosyası güncellendi.");
            }
        }

        private void SeciliNotuTxtAktar()
        {
            if (!(_lstNotlar.SelectedItem is Not secili))
            {
                MessageBox.Show("Dışa aktarmak için önce listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string guvenliAd = string.Concat(secili.Baslik.Split(System.IO.Path.GetInvalidFileNameChars())).Trim();
            if (string.IsNullOrWhiteSpace(guvenliAd))
                guvenliAd = "Not";

            using var dialog = new SaveFileDialog
            {
                Title = "Notu Düz Metin (.txt) Olarak Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"{guvenliAd}.txt",
                DefaultExt = "txt"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _yonetici.DuzMetinAktar(secili, dialog.FileName);
                    _lblDurum.Text = $"Not TXT olarak aktarıldı: {dialog.FileName}";
                    _lblDurum.ForeColor = Color.ForestGreen;
                    MessageBox.Show("Not başarıyla .txt dosyasına aktarıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    _lblDurum.Text = $"TXT aktarma hatası: {ex.Message}";
                    _lblDurum.ForeColor = Color.Firebrick;
                    MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ManuelJsonKaydet()
        {
            try
            {
                _yonetici.JsonKaydet();
                _lblDurum.Text = $"Tüm notlar kaydedildi ({_yonetici.VarsayilanDosyaYolu})";
                _lblDurum.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                _lblDurum.Text = $"Kaydetme hatası: {ex.Message}";
                _lblDurum.ForeColor = Color.Firebrick;
                MessageBox.Show(ex.Message, "Kaydetme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ManuelJsonYukle()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Not JSON Dosyası Seç",
                Filter = "JSON Dosyası (*.json)|*.json|Tüm Dosyalar (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    string bilgi = _yonetici.JsonYukle(dialog.FileName);
                    AlanlariTemizle();
                    ListeyiYenile();
                    _lblDurum.Text = bilgi;
                    _lblDurum.ForeColor = Color.ForestGreen;
                }
                catch (Exception ex)
                {
                    AlanlariTemizle();
                    ListeyiYenile();
                    _lblDurum.Text = $"Yükleme hatası: {ex.Message}";
                    _lblDurum.ForeColor = Color.Firebrick;
                    MessageBox.Show(ex.Message, "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OtomatikJsonKaydet(string basariliMesaj)
        {
            try
            {
                _yonetici.JsonKaydet();
                _lblDurum.Text = basariliMesaj;
                _lblDurum.ForeColor = Color.ForestGreen;
            }
            catch (Exception ex)
            {
                _lblDurum.Text = $"Otomatik kayıt hatası: {ex.Message}";
                _lblDurum.ForeColor = Color.Firebrick;
                MessageBox.Show(ex.Message, "Otomatik Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try
            {
                _yonetici.JsonKaydet();
            }
            catch
            {
                // Kapanışta kritik kilitlenme olmaması için sessiz geçilir.
            }
        }

        private bool GirdiGecerliMi(out string baslik, out string icerik)
        {
            baslik = _txtBaslik.Text.Trim();
            icerik = _rtbIcerik.Text;

            if (string.IsNullOrWhiteSpace(baslik))
            {
                MessageBox.Show("Lütfen bir not başlığı girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtBaslik.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(icerik))
            {
                MessageBox.Show("Lütfen not içeriğini boş bırakmayın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _rtbIcerik.Focus();
                return false;
            }

            return true;
        }

        private void AlanlariTemizle()
        {
            _seciliNotId = null;
            _lstNotlar.ClearSelected();
            _txtBaslik.Clear();
            _rtbIcerik.Clear();
            TarihEtiketiniGuncelle(null);
            ButonDurumlariniGuncelle();
            _txtBaslik.Focus();
        }

        private void TarihEtiketiniGuncelle(Not? not)
        {
            if (not == null)
            {
                _lblTarihBilgi.Text = "Oluşturma: - | Son Düzenleme: -";
                return;
            }

            _lblTarihBilgi.Text = $"Oluşturma: {not.OlusturulmaTarihi:dd.MM.yyyy HH:mm:ss} | Son Düzenleme: {not.GuncellemeTarihi:dd.MM.yyyy HH:mm:ss}";
        }

        private void ButonDurumlariniGuncelle()
        {
            bool notSecili = _seciliNotId.HasValue && _yonetici.Notlar.Any(n => n.Id == _seciliNotId.Value);
            _btnDuzenle.Enabled = notSecili;
            _btnSil.Enabled = notSecili;
            _btnTxtAktar.Enabled = notSecili;
        }
    }
}