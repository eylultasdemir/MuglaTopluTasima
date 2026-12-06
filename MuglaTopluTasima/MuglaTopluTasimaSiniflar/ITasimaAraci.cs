namespace MuglaTopluTasimaSiniflar
{
    public interface ITasimaAraci
    {
        string aracTipi { get; }
        string hat { get; set; }
        int kapasite { get; set; }
        int yolcuSayisi { get; set; }
        decimal gelir { get; set; }
        string durum { get; set; }

        string YolcuAl();
        string UcretTahsilEt();
        string yolcuIndir();
        int dolulukHesapla();
    }
}