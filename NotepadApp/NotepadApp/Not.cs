using System;

namespace NotepadApp
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
        public DateTime GuncellemeTarihi { get; set; } = DateTime.Now;

        public Not()
        {
        }

        public Not(string baslik, string icerik)
        {
            Id = Guid.NewGuid();
            Baslik = baslik.Trim();
            Icerik = icerik;
            DateTime simdi = DateTime.Now;
            OlusturulmaTarihi = simdi;
            GuncellemeTarihi = simdi;
        }

        public void Guncelle(string yeniBaslik, string yeniIcerik)
        {
            Baslik = yeniBaslik.Trim();
            Icerik = yeniIcerik;
            GuncellemeTarihi = DateTime.Now;
        }

        public override string ToString()
        {
            string baslikGosterim = string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız Not)" : Baslik;
            return $"{baslikGosterim} — {GuncellemeTarihi:dd.MM.yyyy HH:mm}";
        }
    }
}