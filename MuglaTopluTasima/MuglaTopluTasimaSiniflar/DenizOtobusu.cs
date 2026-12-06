namespace MuglaTopluTasimaSiniflar
{
    public class DenizOtobusu : ITasimaAraci, IBakim
    {
        public string aracTipi { get { return "Deniz Otobüsü"; } }
        public string hat { get; set; }
        public int kapasite { get; set; }
        public int yolcuSayisi { get; set; }
        public decimal gelir { get; set; }
        public string durum { get; set; }
        public bool bakimdaMi { get; set; }

        public DenizOtobusu(string hat, int kapasite)
        {
            this.hat = hat;
            this.kapasite = kapasite;
            this.yolcuSayisi = 0;
            this.gelir = 0;
            this.durum = "İskelede";
            this.bakimdaMi = false;
        }

        public string YolcuAl()
        {
            if (bakimdaMi) return $"[{hat}] Deniz otobüsü bakımda, yolcu alınamaz.";
            if (yolcuSayisi >= kapasite) return $"[{hat}] Deniz otobüsü kapasitesi dolu ({yolcuSayisi}/{kapasite}).";

            yolcuSayisi++;
            return $"[{hat}] İskele kapısından yolcu güverteye alındı. ({yolcuSayisi}/{kapasite})";
        }

        public string UcretTahsilEt()
        {
            if (bakimdaMi) return $"[{hat}] Araç bakımda, ücret alınamaz.";

            gelir += 120;
            return $"[{hat}] İskele turnikesinden geçiş ücreti kesildi (120 TL).";
        }

        public string yolcuIndir()
        {
            if (yolcuSayisi <= 0) return $"[{hat}] İnecek yolcu bulunmuyor.";

            yolcuSayisi--;
            return $"[{hat}] Yolcu iskeleye tahliye edildi. ({yolcuSayisi}/{kapasite})";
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
            return $"[{hat}] Deniz otobüsü tersaneye bakıma çekildi.";
        }

        public string sefereCikar()
        {
            bakimdaMi = false;
            durum = "İskelede";
            return $"[{hat}] Deniz otobüsü iskeleye yanaştı, sefere hazır.";
        }
    }
}