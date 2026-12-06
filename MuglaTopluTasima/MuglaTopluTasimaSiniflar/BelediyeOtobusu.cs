namespace MuglaTopluTasimaSiniflar
{
    public class BelediyeOtobusu : ITasimaAraci, IBakim
    {
        public string aracTipi { get { return "Belediye Otobüsü"; } }
        public string hat { get; set; }
        public int kapasite { get; set; }
        public int yolcuSayisi { get; set; }
        public decimal gelir { get; set; }
        public string durum { get; set; }
        public bool bakimdaMi { get; set; }

        public BelediyeOtobusu(string hat, int kapasite)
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
            if (bakimdaMi) return $"[{hat}] Otobüs bakımda, yolcu alınamaz.";
            if (yolcuSayisi >= kapasite) return $"[{hat}] Otobüs dolu ({yolcuSayisi}/{kapasite}).";

            yolcuSayisi++;
            return $"[{hat}] Ön kapıdan yolcu alındı. ({yolcuSayisi}/{kapasite})";
        }

        public string UcretTahsilEt()
        {
            if (bakimdaMi) return $"[{hat}] Araç bakımda, ücret alınamaz.";

            gelir += 25;
            return $"[{hat}] Validatörden Muğla Kart okutuldu (25 TL).";
        }

        public string yolcuIndir()
        {
            if (yolcuSayisi <= 0) return $"[{hat}] Otobüste inecek yolcu yok.";

            yolcuSayisi--;
            return $"[{hat}] Orta kapıdan yolcu indi. ({yolcuSayisi}/{kapasite})";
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
            return $"[{hat}] Belediye otobüsü garaja bakıma çekildi.";
        }

        public string sefereCikar()
        {
            bakimdaMi = false;
            durum = "Seferde";
            return $"[{hat}] Belediye otobüsü tekrar sefere çıktı.";
        }
    }
}
