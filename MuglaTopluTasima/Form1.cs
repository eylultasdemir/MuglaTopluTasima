using MuglaTopluTasimaSiniflar;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MuglaTopluTasima
{
    public partial class Form1 : Form
    {
        // Tüm araçları tek çatıda tutan interface listesi
        List<ITasimaAraci> filo = new List<ITasimaAraci>();

        public Form1()
        {
            InitializeComponent();

            // Buton ve tablo olaylarını bağla
            btnEkle.Click += btnEkle_Click;
            btnYolcuAl.Click += btnYolcuAl_Click;
            btnIndir.Click += btnIndir_Click;
            btnUcret.Click += btnUcret_Click;
            btnBakim.Click += btnBakim_Click;
            dgvFilo.SelectionChanged += dgvFilo_SelectionChanged;

            ekraniHazirla();
        }

        private void ekraniHazirla()
        {
            cmbAracTuru.Items.AddRange(new string[]
            {
                "Belediye Otobüsü",
                "Dolmuş",
                "Deniz Otobüsü",
                "Havalimanı Servisi"
            });
            cmbAracTuru.SelectedIndex = 0;

            // Tablo sütunları
            dgvFilo.Columns.Add("Tur", "Araç Türü");
            dgvFilo.Columns.Add("Hat", "Güzergah");
            dgvFilo.Columns.Add("Yolcu", "Yolcu");
            dgvFilo.Columns.Add("Doluluk", "Doluluk");
            dgvFilo.Columns.Add("Durum", "Durum");

            // YENİ 1: Sütun genişliklerini dengele (yazılar üç nokta olmasın)
            dgvFilo.Columns["Tur"].FillWeight = 130;
            dgvFilo.Columns["Hat"].FillWeight = 150;
            dgvFilo.Columns["Yolcu"].FillWeight = 65;
            dgvFilo.Columns["Doluluk"].FillWeight = 65;
            dgvFilo.Columns["Durum"].FillWeight = 80;

            // YENİ 2: Log kutusuna yatay kaydırma çubuğu ekle (mesajın sonu okunsun)
            lstLog.HorizontalScrollbar = true;

            // Açılışta örnek Muğla hatları hazır gelsin
            filo.Add(new BelediyeOtobusu("Menteşe - Kötekli", 60));
            filo.Add(new Dolmus("Akyaka - Menteşe", 20));
            filo.Add(new DenizOtobusu("Bodrum - Datça", 150));
            filo.Add(new HavalimaniServisi("Menteşe - Dalaman", 45));

            tabloGuncelle(0);
            logYaz("Sistem başlatıldı. Muğla filosu yüklendi.");
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHat.Text))
            {
                MessageBox.Show("Lütfen bir hat / güzergah adı yazın.");
                return;
            }

            string tur = cmbAracTuru.SelectedItem.ToString();
            string hat = txtHat.Text.Trim();
            int kapasite = (int)numKapasite.Value;

            ITasimaAraci yeniArac = null;

            if (tur == "Belediye Otobüsü")
                yeniArac = new BelediyeOtobusu(hat, kapasite);
            else if (tur == "Dolmuş")
                yeniArac = new Dolmus(hat, kapasite);
            else if (tur == "Deniz Otobüsü")
                yeniArac = new DenizOtobusu(hat, kapasite);
            else if (tur == "Havalimanı Servisi")
                yeniArac = new HavalimaniServisi(hat, kapasite);

            if (yeniArac != null)
            {
                filo.Add(yeniArac);
                tabloGuncelle(filo.Count - 1);
                logYaz($"Filoya eklendi: {yeniArac.aracTipi} ({yeniArac.hat})");
                txtHat.Clear();
            }
        }

        private void btnYolcuAl_Click(object sender, EventArgs e)
        {
            ITasimaAraci arac = seciliAracGetir();
            if (arac == null) return;

            string mesaj = arac.YolcuAl();
            logYaz(mesaj);
            tabloGuncelle(dgvFilo.CurrentRow.Index);
        }

        private void btnIndir_Click(object sender, EventArgs e)
        {
            ITasimaAraci arac = seciliAracGetir();
            if (arac == null) return;

            string mesaj = arac.yolcuIndir();
            logYaz(mesaj);
            tabloGuncelle(dgvFilo.CurrentRow.Index);
        }

        private void btnUcret_Click(object sender, EventArgs e)
        {
            ITasimaAraci arac = seciliAracGetir();
            if (arac == null) return;

            string mesaj = arac.UcretTahsilEt();
            logYaz(mesaj);
            tabloGuncelle(dgvFilo.CurrentRow.Index);
        }

        private void btnBakim_Click(object sender, EventArgs e)
        {
            ITasimaAraci arac = seciliAracGetir();
            if (arac == null) return;

            // İkinci interface (IBakim) üzerinden haberleşme
            IBakim bakimAraci = arac as IBakim;
            if (bakimAraci != null)
            {
                string mesaj = bakimAraci.bakimdaMi
                    ? bakimAraci.sefereCikar()
                    : bakimAraci.bakimaAl();

                logYaz(mesaj);
                tabloGuncelle(dgvFilo.CurrentRow.Index);
            }
        }

        private void dgvFilo_SelectionChanged(object sender, EventArgs e)
        {
            sagPanelGuncelle();
        }

        private ITasimaAraci seciliAracGetir()
        {
            if (dgvFilo.CurrentRow == null || dgvFilo.CurrentRow.Index < 0)
            {
                MessageBox.Show("Lütfen tablodan bir araç seçin.");
                return null;
            }
            return filo[dgvFilo.CurrentRow.Index];
        }

        private void tabloGuncelle(int seciliIndex)
        {
            dgvFilo.Rows.Clear();

            decimal toplamGelir = 0;

            foreach (ITasimaAraci arac in filo)
            {
                dgvFilo.Rows.Add(
                    arac.aracTipi,
                    arac.hat,
                    $"{arac.yolcuSayisi}/{arac.kapasite}",
                    $"%{arac.dolulukHesapla()}",
                    arac.durum
                );
                toplamGelir += arac.gelir;
            }

            lblGelir.Text = $"Günlük Gelir: {toplamGelir} TL";

            if (dgvFilo.Rows.Count > 0)
            {
                if (seciliIndex < 0 || seciliIndex >= dgvFilo.Rows.Count)
                    seciliIndex = 0;

                dgvFilo.ClearSelection();
                dgvFilo.Rows[seciliIndex].Selected = true;
                dgvFilo.CurrentCell = dgvFilo.Rows[seciliIndex].Cells[0];
            }

            sagPanelGuncelle();
        }

        private void sagPanelGuncelle()
        {
            if (dgvFilo.CurrentRow == null || dgvFilo.CurrentRow.Index >= filo.Count)
                return;

            ITasimaAraci arac = filo[dgvFilo.CurrentRow.Index];
            int doluluk = arac.dolulukHesapla();

            lblDoluluk.Text = $"{arac.hat} - Doluluk: %{doluluk}";
            prgDoluluk.Value = doluluk > 100 ? 100 : doluluk;

            IBakim bakimAraci = arac as IBakim;
            if (bakimAraci != null)
            {
                btnBakim.Text = bakimAraci.bakimdaMi ? "Sefere Çıkar" : "Bakıma Al";
            }
        }

        private void logYaz(string mesaj)
        {
            string saat = DateTime.Now.ToString("HH:mm:ss");
            lstLog.Items.Insert(0, $"[{saat}] {mesaj}");
        }

        private void cmbAracTuru_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}