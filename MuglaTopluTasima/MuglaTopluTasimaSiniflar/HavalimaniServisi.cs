namespace MuglaTopluTasimaSiniflar
{
    public class HavalimaniServisi : ITasimaAraci, IBakim
    {
        public string aracTipi { get { return "Havalimanı Servisi"; } }
        public string hat { get; set; }
        public int kapasite { get; set; }
        public int yolcuSayisi { get; set; }
        public decimal gelir { get; set; }
        public string durum { get; set; }
        public bool bakimdaMi { get; set; }

        public HavalimaniServisi(string hat, int kapasite)
        {
            this.hat = hat;
            this.kapasite = kapasite;
            this.yolcuSayisi = 0;
            this.gelir = 0;
            this.durum = "Seferde";
            this.bakimdaMi = false;
        }

        public string YolcuAl()
        {
            if (bakimdaMi) return $"[{hat}] Servis bakımda, yolcu alınamaz.";
            if (yolcuSayisi >= kapasite) return $"[{hat}] Tüm koltuklar dolu, ayakta yolcu alınmaz.";

            yolcuSayisi++;
            return $"[{hat}] Koltuk kontrolüyle yolcu alındı. ({yolcuSayisi}/{kapasite})";
        }

        public string UcretTahsilEt()
        {
            if (bakimdaMi) return $"[{hat}] Servis bakımda, ücret alınamaz.";

            gelir += 180;
            return $"[{hat}] QR bilet / kredi kartı ile havalimanı ücreti alındı (180 TL).";
        }

        public string yolcuIndir()
        {
            if (yolcuSayisi <= 0) return $"[{hat}] Serviste yolcu kalmadı.";

            yolcuSayisi--;
            return $"[{hat}] Terminal kapısında yolcu indirildi. ({yolcuSayisi}/{kapasite})";
        }

        public int dolulukHesapla()
        {
            if (kapasite == 0) return 0;
            return (yolcuSayisi * 100) / kapasite;
        }

        public string bakimaAl()
        {
            bakimdaMi = true;
            durum = "Bakımda";
            yolcuSayisi = 0;
            return $"[{hat}] Havalimanı servisi bakıma alındı.";
        }

        public string sefereCikar()
        {
            bakimdaMi = false;
            durum = "Seferde";
            return $"[{hat}] Havalimanı servisi sefere başladı.";
        }
    }
}