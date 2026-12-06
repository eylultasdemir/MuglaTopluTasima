namespace MuglaTopluTasimaSiniflar
{
    public class Dolmus : ITasimaAraci, IBakim
    {
        public string aracTipi { get { return "Dolmuş"; } }
        public string hat { get; set; }
        public int kapasite { get; set; }
        public int yolcuSayisi { get; set; }
        public decimal gelir { get; set; }
        public string durum { get; set; }
        public bool bakimdaMi { get; set; }

        public Dolmus(string hat, int kapasite)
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
            if (bakimdaMi) return $"[{hat}] Dolmuş bakımda, yolcu alınamaz.";
            if (yolcuSayisi >= kapasite) return $"[{hat}] Dolmuşta yer kalmadı ({yolcuSayisi}/{kapasite}).";

            yolcuSayisi++;
            return $"[{hat}] Dolmuşa yolcu bindi. ({yolcuSayisi}/{kapasite})";
        }

        public string UcretTahsilEt()
        {
            if (bakimdaMi) return $"[{hat}] Araç bakımda, ücret alınamaz.";

            gelir += 30;
            return $"[{hat}] Şoföre nakit/temassız ücret ödendi (30 TL).";
        }

        public string yolcuIndir()
        {
            if (yolcuSayisi <= 0) return $"[{hat}] Dolmuş zaten boş.";

            yolcuSayisi--;
            return $"[{hat}] Müsait bir yerde yolcu indirildi. ({yolcuSayisi}/{kapasite})";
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
            return $"[{hat}] Dolmuş bakıma alındı.";
        }

        public string sefereCikar()
        {
            bakimdaMi = false;
            durum = "Seferde";
            return $"[{hat}] Dolmuş hatta döndü.";
        }
    }
}