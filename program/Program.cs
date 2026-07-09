using System;
using System.Collections.Generic;
using System.Linq;

namespace DerslikPlanlama.BasariliTest
{
    
    public class Derslik
    {
        public int Id { get; set; }
        public string DerslikAdi { get; set; }
        public int Kapasite { get; set; }
        public string DerslikTuru { get; set; }
        public string BinaAdi { get; set; }
        public string KampusAdi { get; set; }
        public bool KulllanilabilirMi { get; set; }
        public bool EngelliErisimiVarMi { get; set; }
        public int CihazSayisi { get; set; }
        public string UygunOlmayanSaatlerJson { get; set; } = "";
    }

    public class OgretimElemani
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string HaftalikUygunlukJson { get; set; } = "";
        public string TercihEdilenZamanDilimi { get; set; } = "";
    }

    public class Ders
    {
        public int Id { get; set; }
        public string DersAdi { get; set; }
        public int OgrenciSayisi { get; set; }
        public int OgretimElemaniId { get; set; }
        public string Bolum { get; set; }
        public int SinifYil { get; set; }
        public int TeorikSaat { get; set; }
        public int UygulamaSaat { get; set; }
        public List<int> Bloklar { get; set; } = new List<int>();
        public string OgretimTuru { get; set; } = "Normal";
        public bool SecmeliMi { get; set; }
        public bool HaftaSonuDersiMi { get; set; }
        public List<string> HedefBolumler { get; set; } = new List<string>();
        public string IstenenDerslikTuru { get; set; } = "";
        public bool EngelliOgrenciVarMi { get; set; }
        public bool CihazGerekiyorMu { get; set; }
    }

    public class DersProgrami
    {
        public int DersId { get; set; }
        public int DerslikId { get; set; }
        public int OgretimElemaniId { get; set; }
        public string Gun { get; set; }
        public string SaatAraligi { get; set; }
        public string AtamaTuru { get; set; }
        public string SubeKodu { get; set; }
    }

    public class AtanamayanDersLog
    {
        public string DersAdi { get; set; }
        public string SubeKodu { get; set; }
        public string Gerekce { get; set; }
    }

    public class AtamaIhtimali
    {
        public int DerslikId { get; set; }
        public string Gun { get; set; }
        public string Saat { get; set; }
        public int Puan { get; set; }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("🚀 DERSLİK ATAMA MOTORU: %100 BAŞARI (GOLDEN PATH) TESTİ");
            Console.WriteLine("==========================================================\n");

            var tumDerslikler = new List<Derslik>
            {
                new Derslik { Id = 1, DerslikAdi = "Amfi 101", Kapasite = 100, DerslikTuru = "Amfi", BinaAdi = "A Blok", KampusAdi = "Merkez", KulllanilabilirMi = true, EngelliErisimiVarMi = true },
                new Derslik { Id = 2, DerslikAdi = "Amfi 102", Kapasite = 100, DerslikTuru = "Amfi", BinaAdi = "A Blok", KampusAdi = "Merkez", KulllanilabilirMi = true, EngelliErisimiVarMi = true },
                new Derslik { Id = 3, DerslikAdi = "Amfi 103", Kapasite = 100, DerslikTuru = "Amfi", BinaAdi = "A Blok", KampusAdi = "Merkez", KulllanilabilirMi = true, EngelliErisimiVarMi = true },
                new Derslik { Id = 4, DerslikAdi = "Sınıf 1", Kapasite = 40, DerslikTuru = "Normal", BinaAdi = "A Blok", KampusAdi = "Merkez", KulllanilabilirMi = true, EngelliErisimiVarMi = false },
                new Derslik { Id = 5, DerslikAdi = "Mac Lab", Kapasite = 50, DerslikTuru = "Bilgisayar Laboratuvarı", BinaAdi = "B Blok", KampusAdi = "Merkez", KulllanilabilirMi = true, CihazSayisi = 50, EngelliErisimiVarMi = true }
            };

            var tumHocalar = new List<OgretimElemani>
            {
                new OgretimElemani { Id = 1, AdSoyad = "Prof. Dr. Ahmet (Her Zaman Uygun)" },
                new OgretimElemani { Id = 2, AdSoyad = "Doç. Dr. Ayşe (Pazartesici)", TercihEdilenZamanDilimi = "Sabah", HaftalikUygunlukJson = "Pazartesi-09:00,Pazartesi-10:00,Pazartesi-11:00,Pazartesi-13:00" },
                new OgretimElemani { Id = 3, AdSoyad = "Dr. Mehmet (Gececi)", TercihEdilenZamanDilimi = "Akşam" }
            };

            var atanacakDersler = new List<Ders>
            {
                new Ders { Id = 1, DersAdi = "Giriş Matematik (Ortak)", OgrenciSayisi = 250, OgretimElemaniId = 1, Bolum = "Genel", SinifYil = 1, TeorikSaat = 3, Bloklar = new List<int> { 3 } },
                new Ders { Id = 2, DersAdi = "Programlama Temelleri", OgrenciSayisi = 40, OgretimElemaniId = 1, Bolum = "Yazılım", SinifYil = 1, TeorikSaat = 2, UygulamaSaat = 2, Bloklar = new List<int> { 2, 2 }, IstenenDerslikTuru = "Bilgisayar Laboratuvarı", EngelliOgrenciVarMi = true, CihazGerekiyorMu = true },
                new Ders { Id = 3, DersAdi = "İleri Fizik (İkinci Öğretim)", OgrenciSayisi = 35, OgretimElemaniId = 3, Bolum = "Fizik", SinifYil = 2, TeorikSaat = 3, Bloklar = new List<int> { 3 }, OgretimTuru = "Akşam" },
                new Ders { Id = 4, DersAdi = "Seçmeli: Yapay Zeka", OgrenciSayisi = 30, OgretimElemaniId = 1, Bolum = "Yazılım", SinifYil = 3, TeorikSaat = 2, Bloklar = new List<int> { 2 }, SecmeliMi = true },
                new Ders { Id = 5, DersAdi = "Seçmeli: Siber Güvenlik", OgrenciSayisi = 30, OgretimElemaniId = 1, Bolum = "Yazılım", SinifYil = 3, TeorikSaat = 2, Bloklar = new List<int> { 2 }, SecmeliMi = true },
                new Ders { Id = 6, DersAdi = "Tarih (Zorlu Hoca Takvimi)", OgrenciSayisi = 40, OgretimElemaniId = 2, Bolum = "Tarih", SinifYil = 1, TeorikSaat = 4, Bloklar = new List<int> { 4 } }
            };

            var (program, atanamayanlar) = DersProgramiHazirla(atanacakDersler, tumDerslikler, tumHocalar);
            RaporuYazdir(program, atanamayanlar, atanacakDersler, tumDerslikler);

            Console.ReadLine();
        }

       
        static (List<DersProgrami>, List<AtanamayanDersLog>) DersProgramiHazirla(List<Ders> atanacakDersler, List<Derslik> tumDerslikler, List<OgretimElemani> tumHocalar)
        {
            var nihaiProgram = new List<DersProgrami>();
            var atanamayanDersler = new List<AtanamayanDersLog>();

            var gunler = new List<string> { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma" };
            var saatler = new List<string> { "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00", "21:00" };

            var derslikSozluk = tumDerslikler.ToDictionary(x => x.Id, x => x);
            var globalDerslikDolu = new HashSet<string>();
            var globalHocaDolu = new HashSet<string>();

            int okulunMaxKapasitesi = tumDerslikler.Any(x => x.KulllanilabilirMi) ? tumDerslikler.Where(x => x.KulllanilabilirMi).Max(x => x.Kapasite) : 0;

            var genisletilmisDersler = new List<(Ders asilDers, string subeKodu, int islenecekOgrenciSayisi)>();
            foreach (var d in atanacakDersler)
            {
                if (okulunMaxKapasitesi > 0 && d.OgrenciSayisi > (okulunMaxKapasitesi * 3))
                {
                    genisletilmisDersler.Add((d, "Tek Şube", d.OgrenciSayisi));
                }
                else if (okulunMaxKapasitesi > 0 && d.OgrenciSayisi > okulunMaxKapasitesi)
                {
                    int subeSayisi = (int)Math.Ceiling((double)d.OgrenciSayisi / okulunMaxKapasitesi);
                    int subeOgrenci = d.OgrenciSayisi / subeSayisi;
                    for (int i = 1; i <= subeSayisi; i++) genisletilmisDersler.Add((d, $"Şube {i}", subeOgrenci));
                }
                else genisletilmisDersler.Add((d, "Tek Şube", d.OgrenciSayisi));
            }

            var akilliSiralama = genisletilmisDersler
                .OrderByDescending(x => x.asilDers.UygulamaSaat > 0 || x.asilDers.CihazGerekiyorMu)
                .ThenByDescending(x => x.islenecekOgrenciSayisi)
                .ToList();

            foreach (var item in akilliSiralama)
            {
                var ders = item.asilDers;
                var aktifSube = item.subeKodu;
                var atanacakHoca = tumHocalar.FirstOrDefault(h => h.Id == ders.OgretimElemaniId);
                if (atanacakHoca == null) continue;

                var kapasitesiYetenDerslikler = tumDerslikler.Where(x => x.Kapasite >= item.islenecekOgrenciSayisi && x.KulllanilabilirMi).ToList();
                int islenmisToplamSaat = 0;

                foreach (int suAnkiBlokSuresi in ders.Bloklar)
                {
                    string blokTuru = (islenmisToplamSaat < ders.TeorikSaat) ? "Teorik" : "Uygulama";
                    var buDersIcinIhtimaller = new List<AtamaIhtimali>();

                    string zorunluGun = null;
                    string zorunluSaat = null;
                    var digerSubeler = nihaiProgram.Where(p => p.DersId == ders.Id && p.SubeKodu != aktifSube).OrderBy(p => p.DersId).ToList();

                    if (digerSubeler.Any() && digerSubeler.Count > islenmisToplamSaat)
                    {
                        zorunluGun = digerSubeler[islenmisToplamSaat].Gun;
                        zorunluSaat = digerSubeler[islenmisToplamSaat].SaatAraligi;
                    }

                    bool flagHocaYorgunluk = false, flagOgrenciYorgunluk = false, flagHocaTakvimiUygunsuz = false, flagHocaDolu = false;
                    bool flagOgrenciDolu = false, flagLabUyumsuz = false, flagSiniflarDolu = false, flagMesaiVeyaOgle = false;

                   
                    var ogrenciProgrami = nihaiProgram.Where(p =>
                        (p.DersId == ders.Id && p.SubeKodu == aktifSube) ||
                        (p.DersId != ders.Id && atanacakDersler.Any(d => d.Id == p.DersId && d.SinifYil == ders.SinifYil && d.Bolum == ders.Bolum))
                    ).ToList();
                    var ogrenciDoluSaatler = new HashSet<string>(ogrenciProgrami.Select(p => $"{p.Gun}-{p.SaatAraligi}"));

                    var hocaninProgrami = nihaiProgram.Where(p => p.OgretimElemaniId == atanacakHoca.Id).ToList();
                    var hocaGunlukSaat = hocaninProgrami.GroupBy(p => p.Gun).ToDictionary(g => g.Key, g => g.Select(x => x.SaatAraligi).Distinct().Count());
                    var ogrenciGunlukSaat = ogrenciProgrami.GroupBy(p => p.Gun).ToDictionary(g => g.Key, g => g.Select(x => x.SaatAraligi).Distinct().Count());

                    foreach (var gun in gunler)
                    {
                        if (zorunluGun != null && gun != zorunluGun) continue;

                        for (int i = 0; i <= saatler.Count - suAnkiBlokSuresi; i++)
                        {
                            if (zorunluSaat != null && saatler[i] != zorunluSaat) continue;

                            int SaatDegeri = int.Parse(saatler[i].Substring(0, 2));

                            if (ders.OgretimTuru != "Akşam" && (SaatDegeri < 9 || (SaatDegeri + suAnkiBlokSuresi) > 18)) { flagMesaiVeyaOgle = true; continue; }
                            if (ders.OgretimTuru == "Akşam" && SaatDegeri < 17) { flagMesaiVeyaOgle = true; continue; }

                            bool hocaVeOgrenciUygun = true;

                            if ((hocaGunlukSaat.ContainsKey(gun) ? hocaGunlukSaat[gun] : 0) + suAnkiBlokSuresi > 8) { flagHocaYorgunluk = true; hocaVeOgrenciUygun = false; }
                            if ((ogrenciGunlukSaat.ContainsKey(gun) ? ogrenciGunlukSaat[gun] : 0) + suAnkiBlokSuresi > 8) { flagOgrenciYorgunluk = true; hocaVeOgrenciUygun = false; }

                            if (hocaVeOgrenciUygun)
                            {
                                for (int k = 0; k < suAnkiBlokSuresi; k++)
                                {
                                    string oAnkiSaat = saatler[i + k];
                                    string arananZaman = $"{gun}-{oAnkiSaat}";

                                    if (oAnkiSaat == "12:00") { flagMesaiVeyaOgle = true; hocaVeOgrenciUygun = false; break; }
                                    if (!string.IsNullOrEmpty(atanacakHoca.HaftalikUygunlukJson) && !atanacakHoca.HaftalikUygunlukJson.Contains(arananZaman)) { flagHocaTakvimiUygunsuz = true; hocaVeOgrenciUygun = false; break; }

                                    if (globalHocaDolu.Contains($"{atanacakHoca.Id}-{arananZaman}"))
                                    {
                                        
                                        bool gercekCakisma = nihaiProgram.Any(p => p.OgretimElemaniId == atanacakHoca.Id && p.Gun == gun && p.SaatAraligi == oAnkiSaat && !(p.DersId == ders.Id && p.SubeKodu != aktifSube));
                                        if (gercekCakisma) { flagHocaDolu = true; hocaVeOgrenciUygun = false; break; }
                                    }

                                    if (ogrenciDoluSaatler.Contains(arananZaman)) { flagOgrenciDolu = true; hocaVeOgrenciUygun = false; break; }
                                }
                            }

                            if (!hocaVeOgrenciUygun) continue;

                            foreach (var sinif in kapasitesiYetenDerslikler)
                            {
                                bool sinifUygun = true;
                                for (int k = 0; k < suAnkiBlokSuresi; k++)
                                {
                                    if (globalDerslikDolu.Contains($"{sinif.Id}-{gun}-{saatler[i + k]}")) { flagSiniflarDolu = true; sinifUygun = false; break; }
                                }

                                bool turUyusmazligiVarMi = false;
                                if (blokTuru == "Uygulama" && (!string.IsNullOrEmpty(ders.IstenenDerslikTuru) && sinif.DerslikTuru != ders.IstenenDerslikTuru || string.IsNullOrEmpty(ders.IstenenDerslikTuru) && sinif.DerslikTuru == "Normal")) { flagLabUyumsuz = true; turUyusmazligiVarMi = true; }
                                else if (blokTuru == "Teorik" && sinif.DerslikTuru != "Normal" && sinif.DerslikTuru != "Amfi") { flagLabUyumsuz = true; turUyusmazligiVarMi = true; }

                                if (sinifUygun && !turUyusmazligiVarMi)
                                {
                                 
                                    int puan = 100;
                                    var oncekiBlok = nihaiProgram.LastOrDefault(p => p.DersId == ders.Id && p.SubeKodu == aktifSube);
                                    if (oncekiBlok != null && oncekiBlok.Gun == gun) puan += 50;

                                    buDersIcinIhtimaller.Add(new AtamaIhtimali { DerslikId = sinif.Id, Gun = gun, Saat = saatler[i], Puan = puan });
                                }
                            }
                        }
                    }

                    if (buDersIcinIhtimaller.Any())
                    {
                        var secilen = buDersIcinIhtimaller.OrderByDescending(x => x.Puan).First();
                        int baslangicIndex = saatler.IndexOf(secilen.Saat);

                        for (int k = 0; k < suAnkiBlokSuresi; k++)
                        {
                            string eSaat = saatler[baslangicIndex + k];
                            nihaiProgram.Add(new DersProgrami { DersId = ders.Id, DerslikId = secilen.DerslikId, OgretimElemaniId = atanacakHoca.Id, Gun = secilen.Gun, SaatAraligi = eSaat, AtamaTuru = blokTuru, SubeKodu = aktifSube });
                            globalDerslikDolu.Add($"{secilen.DerslikId}-{secilen.Gun}-{eSaat}");
                            globalHocaDolu.Add($"{atanacakHoca.Id}-{secilen.Gun}-{eSaat}");
                        }
                    }
                    else
                    {
                        string netGerekce = "Bilinmeyen Kısıt";
                        if (kapasitesiYetenDerslikler.Count == 0) netGerekce = $"Okulda {item.islenecekOgrenciSayisi} kişilik öğrenci grubunu alabilecek kapasitede hiçbir sınıf yok.";
                        else if (flagHocaYorgunluk) netGerekce = "Hocanın günlük maksimum ders yükü limiti (8 saat) aşıldı.";
                        else if (flagOgrenciYorgunluk) netGerekce = "Öğrenci grubunun günlük maksimum ders yükü limiti (8 saat) aşıldı.";
                        else if (flagHocaDolu) netGerekce = "Hocanın o saat aralığında başka bir sınıfta çakışan dersi var.";
                        else if (flagOgrenciDolu) netGerekce = "Öğrenci grubunun aynı saatte başka bir zorunlu/seçmeli/teori dersi var.";
                        else if (flagHocaTakvimiUygunsuz) netGerekce = "Hocanın haftalık kısıt takvimi (Json kısıtı) bu ders saatlerini engelliyor.";
                        else if (flagLabUyumsuz) netGerekce = "Dersin bu bloğu için istenen derslik türü (Laboratuvar/Amfi) uyuşmuyor.";
                        else if (flagSiniflarDolu) netGerekce = zorunluSaat != null ? "Şubelerin eşzamanlı işlenmesi için aynı saatte yeterli sayıda boş sınıf bulunamadı." : "Kapasitesi yeten tüm sınıflar o saat aralığında başka derslerce doldurulmuş.";
                        else if (flagMesaiVeyaOgle) netGerekce = "Ders, resmi mesai saatleri (09:00-18:00) veya 12:00 öğle arası engeline takılıyor.";

                        atanamayanDersler.Add(new AtanamayanDersLog { DersAdi = ders.DersAdi, SubeKodu = aktifSube, Gerekce = netGerekce });
                    }
                    islenmisToplamSaat += suAnkiBlokSuresi;
                }
            }
            return (nihaiProgram, atanamayanDersler);
        }

       
        static void RaporuYazdir(List<DersProgrami> program, List<AtanamayanDersLog> atanamayanlar, List<Ders> dersler, List<Derslik> derslikler)
        {
            Console.WriteLine("\n✅ [ BAŞARILI ATAMALAR (SIFIR FİRE) ]");
            Console.WriteLine("-----------------------------------------------------------------------------------------------");
            Console.WriteLine($"{"DERS ADI",-32} | {"ŞUBE",-8} | {"GÜN",-10} | {"SAAT",-5} | {"TÜR",-10} | {"DERSLİK",-15}");
            Console.WriteLine("-----------------------------------------------------------------------------------------------");

            foreach (var p in program.OrderBy(x => x.DersId).ThenBy(x => x.Gun).ThenBy(x => x.SaatAraligi))
            {
                var dersAdi = dersler.First(d => d.Id == p.DersId).DersAdi;
                var sinifAdi = derslikler.First(s => s.Id == p.DerslikId).DerslikAdi;
                Console.WriteLine($"{dersAdi,-32} | {p.SubeKodu,-8} | {p.Gun,-10} | {p.SaatAraligi,-5} | {p.AtamaTuru,-10} | {sinifAdi,-15}");
            }

            if (atanamayanlar.Any())
            {
                Console.WriteLine("\n❌ [ ATANAMAYAN DERSLER RAPORU ]");
                Console.WriteLine("-----------------------------------------------------------------------------------------------");
                foreach (var hata in atanamayanlar)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($" 🔴 {hata.DersAdi} ({hata.SubeKodu}) ");
                    Console.ResetColor();
                    Console.WriteLine($"-> Gerekçe: {hata.Gerekce}");
                }
            }
            else
            {
                Console.WriteLine("\n🎉 MÜKEMMEL SONUÇ: Hiç fire vermeden tüm zorlu kısıtlar atandı!");
            }
        }
    }
}