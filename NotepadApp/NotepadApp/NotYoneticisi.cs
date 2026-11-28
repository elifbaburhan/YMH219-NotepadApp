using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace NotepadApp
{
    public class NotYoneticisi
    {
        private readonly List<Not> _notlar = new List<Not>();
        public string VarsayilanDosyaYolu { get; }

        public IReadOnlyList<Not> Notlar => _notlar;

        public NotYoneticisi(string? dosyaYolu = null)
        {
            string varsayilanKlasor = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            VarsayilanDosyaYolu = dosyaYolu ?? Path.Combine(varsayilanKlasor, "notlar.json");
        }

        public Not NotEkle(string baslik, string icerik)
        {
            var yeniNot = new Not(baslik, icerik);
            _notlar.Add(yeniNot);
            return yeniNot;
        }

        public bool NotDuzenle(Guid id, string yeniBaslik, string yeniIcerik)
        {
            Not? hedef = _notlar.FirstOrDefault(n => n.Id == id);
            if (hedef == null)
                return false;

            hedef.Guncelle(yeniBaslik, yeniIcerik);
            return true;
        }

        public bool NotSil(Guid id)
        {
            Not? hedef = _notlar.FirstOrDefault(n => n.Id == id);
            if (hedef == null)
                return false;

            _notlar.Remove(hedef);
            return true;
        }

        public void JsonKaydet(string? hedefYol = null)
        {
            string yol = hedefYol ?? VarsayilanDosyaYolu;

            try
            {
                string? klasor = Path.GetDirectoryName(yol);
                if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
                {
                    Directory.CreateDirectory(klasor);
                }

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string jsonMetni = JsonSerializer.Serialize(_notlar, options);

                using (var fs = new FileStream(yol, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(fs, new UTF8Encoding(false)))
                {
                    writer.Write(jsonMetni);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new IOException($"Dosyaya yazma izni reddedildi: {yol}", ex);
            }
            catch (IOException ex)
            {
                throw new IOException($"JSON dosyası kaydedilirken G/Ç hatası oluştu: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Notlar serileştirilirken beklenmeyen bir hata oluştu: {ex.Message}", ex);
            }
        }

        public string JsonYukle(string? kaynakYol = null)
        {
            string yol = kaynakYol ?? VarsayilanDosyaYolu;
            _notlar.Clear();

            if (!File.Exists(yol))
            {
                return "Kayıt dosyası bulunamadı; yeni boş not listesi oluşturuldu.";
            }

            try
            {
                string jsonMetni;
                using (var fs = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var reader = new StreamReader(fs, Encoding.UTF8))
                {
                    jsonMetni = reader.ReadToEnd();
                }

                if (string.IsNullOrWhiteSpace(jsonMetni))
                {
                    return "Kayıt dosyası boştu; temiz liste ile başlandı.";
                }

                List<Not>? yuklenen = JsonSerializer.Deserialize<List<Not>>(jsonMetni);
                if (yuklenen == null)
                {
                    throw new JsonException("JSON içeriği geçerli bir not listesine dönüştürülemedi.");
                }

                foreach (Not n in yuklenen)
                {
                    if (n != null)
                    {
                        if (n.Id == Guid.Empty)
                            n.Id = Guid.NewGuid();
                        if (n.OlusturulmaTarihi == default)
                            n.OlusturulmaTarihi = DateTime.Now;
                        if (n.GuncellemeTarihi == default)
                            n.GuncellemeTarihi = n.OlusturulmaTarihi;

                        _notlar.Add(n);
                    }
                }

                return $"{_notlar.Count} not JSON dosyasından geri yüklendi.";
            }
            catch (JsonException ex)
            {
                _notlar.Clear();
                throw new InvalidDataException($"Kayıt dosyası bozuk veya geçersiz JSON formatında: {ex.Message}", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                _notlar.Clear();
                throw new IOException($"Kayıt dosyasına erişim izni yok: {yol}", ex);
            }
            catch (IOException ex)
            {
                _notlar.Clear();
                throw new IOException($"Kayıt dosyası okunurken hata oluştu: {ex.Message}", ex);
            }
        }

        public void DuzMetinAktar(Not not, string txtDosyaYolu)
        {
            if (not == null)
                throw new ArgumentNullException(nameof(not));

            try
            {
                string? klasor = Path.GetDirectoryName(txtDosyaYolu);
                if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
                {
                    Directory.CreateDirectory(klasor);
                }

                var sb = new StringBuilder();
                sb.AppendLine($"Başlık: {not.Baslik}");
                sb.AppendLine($"Oluşturulma: {not.OlusturulmaTarihi:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine($"Son Düzenleme: {not.GuncellemeTarihi:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine(new string('-', 45));
                sb.AppendLine(not.Icerik);

                using (var fs = new FileStream(txtDosyaYolu, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(fs, new UTF8Encoding(false)))
                {
                    writer.Write(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                throw new IOException($"TXT dışa aktarma sırasında hata oluştu: {ex.Message}", ex);
            }
        }
    }
}