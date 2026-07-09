using System;
using System.Collections.Generic;
using System.Linq;
using DerslikPlanlama.Models;
using DerslikPlanlama.Data;

namespace DerslikPlanlama.Services
{
    public class AtamaIhtimali
    {
        public int DerslikId { get; set; }
        public string Gun { get; set; }
        public string Saat { get; set; }
        public int Puan { get; set; }
    }

    public class AtanamayanDersLog
    {
        public int Id { get; set; }
        public string DersAdi { get; set; }
        public string SubeKodu { get; set; }
        public int OgrenciSayisi { get; set; }
        public string Gerekce { get; set; }
    }

    public class KararAlgoritmasi
    {
        private readonly OkulContext _context;

        public KararAlgoritmasi(OkulContext context)
        {
            _context = context;
        }

        public void DersProgramiHazirla(int aktifDonemId)
        {
            
            float KATSAYI_OGRENCI_MIKNATIS = 25f; 
            float KATSAYI_BLOK_BIRLESTIRME = 20f; 
            float KATSAYI_KAPASITE = 20f; 
            float KATSAYI_BOS_GUN_KORUMA = 15f; 
            float KATSAYI_HOCA_MIKNATIS = 10f; 
            float KATSAYI_HOCA_TERCIH = 10f; 

            int MAKSIMUM_GUNLUK_DERS_SAATI = 8;     
            int MAKSIMUM_OGRENCI_GUNLUK_SAATI = 8;  

            var gunler = new List<string> { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
            var saatler = new List<string> { "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00", "17:00", "18:00", "19:00", "20:00", "21:00" };

            var tumDerslikler = _context.Derslikler.ToList();
            var tumHocalar = _context.OgretimElemanlari.ToList();
            var atanacakDersler = _context.Dersler.Where(d => d.DonemId == aktifDonemId).ToList();

            var nihaiProgram = new List<DersProgrami>();
            var atanamayanDersler = new List<AtanamayanDersLog>();

          
            var derslikSozluk = tumDerslikler.ToDictionary(x => x.Id, x => x);
            var globalDerslikDolu = new HashSet<string>();
            var globalHocaDolu = new HashSet<string>();

            int okulunMaxKapasitesi = tumDerslikler.Any(x => x.KulllanilabilirMi)
                ? tumDerslikler.Where(x => x.KulllanilabilirMi).Max(x => x.Kapasite)
                : 0;

            var genisletilmisDersler = new List<(Ders asilDers, string subeKodu, int islenecekOgrenciSayisi)>();

            foreach (var d in atanacakDersler)
            {
                if (okulunMaxKapasitesi > 0 && d.OgrenciSayisi > okulunMaxKapasitesi)
                {
                    int subeSayisi = (int)Math.Ceiling((double)d.OgrenciSayisi / okulunMaxKapasitesi);
                    int subeOgrenci = d.OgrenciSayisi / subeSayisi;
                    for (int i = 1; i <= subeSayisi; i++)
                    {
                        genisletilmisDersler.Add((d, $"Şube {i}", subeOgrenci));
                    }
                }
                else
                {
                    genisletilmisDersler.Add((d, "Tek Şube", d.OgrenciSayisi));
                }
            }

           
            var akilliSiralama = genisletilmisDersler
                .OrderByDescending(x => x.asilDers.UygulamaSaat > 0 || x.asilDers.CihazGerekiyorMu)
                .ThenByDescending(x => x.islenecekOgrenciSayisi)
                .ThenByDescending(x => tumHocalar.FirstOrDefault(h => h.Id == x.asilDers.OgretimElemaniId)?.HaftalikUygunlukJson?.Length ?? 0)
                .ToList();

         
            foreach (var item in akilliSiralama)
            {
                var ders = item.asilDers;
                var aktifSube = item.subeKodu;
                var aktifOgrenciSayisi = item.islenecekOgrenciSayisi;

                var atanacakHoca = tumHocalar.FirstOrDefault(h => h.Id == ders.OgretimElemaniId);
                if (atanacakHoca == null) continue;

                var kapasitesiYetenDerslikler = tumDerslikler.Where(x => x.Kapasite >= aktifOgrenciSayisi && x.KulllanilabilirMi).ToList();
                int islenmisToplamSaat = 0;

                var dersBloklari = ders.Bloklar ?? new List<int>();

              
                var kontrolEdilecekBolumler = ders.HedefBolumler != null && ders.HedefBolumler.Any()
                    ? ders.HedefBolumler
                    : new List<string> { ders.Bolum ?? "" };

                for (int b = 0; b < dersBloklari.Count; b++)
                {
                    int suAnkiBlokSuresi = dersBloklari[b];
                    string blokTuru = (islenmisToplamSaat < ders.TeorikSaat) ? "Teorik" : "Uygulama";
                    var buDersIcinIhtimaller = new List<AtamaIhtimali>();

                    var ogrenciProgrami = nihaiProgram.Where(p =>
                        p.DersId != ders.Id &&
                        atanacakDersler.Any(d =>
                            d.Id == p.DersId &&
                            d.SinifYil == ders.SinifYil &&
                            kontrolEdilecekBolumler.Intersect(d.HedefBolumler != null && d.HedefBolumler.Any() ? d.HedefBolumler : new List<string> { d.Bolum ?? "" }).Any()
                        )).ToList();

                    var ogrenciDoluSaatler = new HashSet<string>(ogrenciProgrami.Select(p => $"{p.Gun}-{p.SaatAraligi}"));
                    var ogrenciGunlukSaat = ogrenciProgrami.GroupBy(p => p.Gun).ToDictionary(g => g.Key, g => g.Count());
                    var ogrenciBinaLokasyonlari = ogrenciProgrami.ToDictionary(p => $"{p.Gun}-{p.SaatAraligi}", p => p.DerslikId);

                    var hocaninProgrami = nihaiProgram.Where(p => p.OgretimElemaniId == atanacakHoca.Id).ToList();
                    var hocaGunlukSaat = hocaninProgrami.GroupBy(p => p.Gun).ToDictionary(g => g.Key, g => g.Count());

                    foreach (var gun in gunler)
                    {
                        if (ders.HaftaSonuDersiMi && gun != "Cumartesi" && gun != "Pazar") continue;
                        if (!ders.HaftaSonuDersiMi && (gun == "Cumartesi" || gun == "Pazar")) continue;

                        for (int i = 0; i <= saatler.Count - suAnkiBlokSuresi; i++)
                        {
                            int SaatDegeri = int.Parse(saatler[i].Substring(0, 2));

                           
                            if (ders.OgretimTuru != "Akşam" && (SaatDegeri < 9 || (SaatDegeri + suAnkiBlokSuresi) > 18)) continue;
                            if (ders.OgretimTuru == "Akşam" && SaatDegeri < 17) continue;

                            bool hocaVeOgrenciUygun = true;

                            
                            int hGunluk = hocaGunlukSaat.ContainsKey(gun) ? hocaGunlukSaat[gun] : 0;
                            if (hGunluk + suAnkiBlokSuresi > MAKSIMUM_GUNLUK_DERS_SAATI) hocaVeOgrenciUygun = false;

                            int oGunluk = ogrenciGunlukSaat.ContainsKey(gun) ? ogrenciGunlukSaat[gun] : 0;
                            if (oGunluk + suAnkiBlokSuresi > MAKSIMUM_OGRENCI_GUNLUK_SAATI) hocaVeOgrenciUygun = false;

                            if (hocaVeOgrenciUygun)
                            {
                                for (int k = 0; k < suAnkiBlokSuresi; k++)
                                {
                                    string oAnkiSaat = saatler[i + k];
                                    string arananZaman = $"{gun}-{oAnkiSaat}";

                                    if (oAnkiSaat == "12:00") { hocaVeOgrenciUygun = false; break; }

                                    if (!string.IsNullOrEmpty(atanacakHoca.HaftalikUygunlukJson) && !atanacakHoca.HaftalikUygunlukJson.Contains(arananZaman))
                                    { hocaVeOgrenciUygun = false; break; }

                                  
                                    if (globalHocaDolu.Contains($"{atanacakHoca.Id}-{arananZaman}")) { hocaVeOgrenciUygun = false; break; }

                                   
                                    if (ogrenciDoluSaatler.Contains(arananZaman)) { hocaVeOgrenciUygun = false; break; }
                                }
                            }

                            if (!hocaVeOgrenciUygun) continue;

                          
                            foreach (var sinif in kapasitesiYetenDerslikler)
                            {
                                bool sinifUygun = true;

                                for (int k = 0; k < suAnkiBlokSuresi; k++)
                                {
                                    string oAnkiSaat = saatler[i + k];
                                    string arananZaman = $"{gun}-{oAnkiSaat}";

                                    
                                    if (globalDerslikDolu.Contains($"{sinif.Id}-{arananZaman}")) { sinifUygun = false; break; }
                                    if (!string.IsNullOrEmpty(sinif.UygunOlmayanSaatlerJson) && sinif.UygunOlmayanSaatlerJson.Contains(arananZaman)) { sinifUygun = false; break; }
                                }

                              
                                bool turUyusmazligiVarMi = false;
                                if (blokTuru == "Uygulama")
                                {
                                    if (!string.IsNullOrEmpty(ders.IstenenDerslikTuru) && sinif.DerslikTuru != ders.IstenenDerslikTuru)
                                        turUyusmazligiVarMi = true; 
                                    else if (string.IsNullOrEmpty(ders.IstenenDerslikTuru) && sinif.DerslikTuru == "Normal")
                                        turUyusmazligiVarMi = true; 
                                }
                                else if (blokTuru == "Teorik" && sinif.DerslikTuru != "Normal" && sinif.DerslikTuru != "Amfi")
                                {
                                    turUyusmazligiVarMi = true; 
                                }

                                bool engelliErisimiSorunuVarMi = ders.EngelliOgrenciVarMi && !sinif.EngelliErisimiVarMi;
                                bool cihazYetersizMi = ders.CihazGerekiyorMu && sinif.CihazSayisi < aktifOgrenciSayisi;

                                if (sinifUygun && !turUyusmazligiVarMi && !engelliErisimiSorunuVarMi && !cihazYetersizMi)
                                {
                                    string oncekiSaat = i > 0 ? saatler[i - 1] : "";
                                    if (oncekiSaat == "12:00" && i > 1) oncekiSaat = saatler[i - 2];

                                    string sonrakiSaat = (i + suAnkiBlokSuresi) < saatler.Count ? saatler[i + suAnkiBlokSuresi] : "";
                                    if (sonrakiSaat == "12:00" && (i + suAnkiBlokSuresi + 1) < saatler.Count) sonrakiSaat = saatler[i + suAnkiBlokSuresi + 1];

                                    int sinifKapasite = Math.Max(1, sinif.Kapasite);
                                    float israfOrani = (float)(sinifKapasite - aktifOgrenciSayisi) / sinifKapasite;
                                    float kapasitePuani = (1.0f - israfOrani) * KATSAYI_KAPASITE;

                                   
                                    float ogrenciBasarisi = 0f;

                                    if (ogrenciGunlukSaat.ContainsKey(gun))
                                    {
                                        int? oncekiDerslikId = ogrenciBinaLokasyonlari.ContainsKey($"{gun}-{oncekiSaat}") ? (int?)ogrenciBinaLokasyonlari[$"{gun}-{oncekiSaat}"] : null;
                                        int? sonrakiDerslikId = ogrenciBinaLokasyonlari.ContainsKey($"{gun}-{sonrakiSaat}") ? (int?)ogrenciBinaLokasyonlari[$"{gun}-{sonrakiSaat}"] : null;

                                        if (oncekiDerslikId.HasValue || sonrakiDerslikId.HasValue)
                                        {
                                            bool ayniBinadalarMi = true;
                                            bool ayniKampustelerMi = true;

                                            if (oncekiDerslikId.HasValue)
                                            {
                                                var oncekiSinif = derslikSozluk[oncekiDerslikId.Value];
                                                if (!string.IsNullOrEmpty(oncekiSinif.KampusAdi) && oncekiSinif.KampusAdi != sinif.KampusAdi) ayniKampustelerMi = false;
                                                if (oncekiSinif.BinaAdi != sinif.BinaAdi) ayniBinadalarMi = false;
                                            }
                                            if (sonrakiDerslikId.HasValue)
                                            {
                                                var sonrakiSinif = derslikSozluk[sonrakiDerslikId.Value];
                                                if (!string.IsNullOrEmpty(sonrakiSinif.KampusAdi) && sonrakiSinif.KampusAdi != sinif.KampusAdi) ayniKampustelerMi = false;
                                                if (sonrakiSinif.BinaAdi != sinif.BinaAdi) ayniBinadalarMi = false;
                                            }

                                            
                                            if (!ayniKampustelerMi) continue;

                                            ogrenciBasarisi = ayniBinadalarMi ? 1.0f : 0.5f;
                                        }
                                    }
                                    else { ogrenciBasarisi = 0.5f; }

                                    float ogrenciPuani = ogrenciBasarisi * KATSAYI_OGRENCI_MIKNATIS;

                                    
                                    float hocaTercihBasarisi = 1.0f;
                                    if (!string.IsNullOrEmpty(atanacakHoca.TercihEdilenZamanDilimi))
                                    {
                                        bool saatSabahMi = string.Compare(saatler[i], "12:00") <= 0;
                                        if (atanacakHoca.TercihEdilenZamanDilimi == "Sabah" && !saatSabahMi) hocaTercihBasarisi = 0f;
                                        if (atanacakHoca.TercihEdilenZamanDilimi == "Akşam" && saatSabahMi) hocaTercihBasarisi = 0f;
                                    }
                                    float hocaTercihPuani = hocaTercihBasarisi * KATSAYI_HOCA_TERCIH;

                                    float hocaMiknatisBasarisi = 0f;
                                    if (!hocaGunlukSaat.ContainsKey(gun)) hocaMiknatisBasarisi = 0.5f;
                                    else hocaMiknatisBasarisi = hocaninProgrami.Any(p => p.Gun == gun && (p.SaatAraligi == oncekiSaat || p.SaatAraligi == sonrakiSaat)) ? 1.0f : 0.0f;

                                    float hocaMiknatisPuani = hocaMiknatisBasarisi * KATSAYI_HOCA_MIKNATIS;

                                    
                                    float bosGunBasarisi = (hocaGunlukSaat.ContainsKey(gun) || ogrenciGunlukSaat.ContainsKey(gun)) ? 1.0f : 0f;
                                    float bosGunPuani = bosGunBasarisi * KATSAYI_BOS_GUN_KORUMA;

                                   
                                    float blokBirlestirmeBasarisi = 0.5f;
                                    var buDersinOncekiBloklari = nihaiProgram.Where(p => p.DersId == ders.Id && p.SubeKodu == aktifSube).ToList();

                                    if (buDersinOncekiBloklari.Any())
                                    {
                                        if (buDersinOncekiBloklari.Last().Gun == gun)
                                        {
                                            blokBirlestirmeBasarisi = 0.5f;
                                            if (buDersinOncekiBloklari.Any(p => p.SaatAraligi == oncekiSaat)) blokBirlestirmeBasarisi = 1.0f;
                                        }
                                        else { blokBirlestirmeBasarisi = 0f; }
                                    }
                                    float blokBirlestirmePuani = blokBirlestirmeBasarisi * KATSAYI_BLOK_BIRLESTIRME;

                                    // NİHAİ KARAR
                                    int anlikPuan = (int)Math.Round(kapasitePuani + ogrenciPuani + hocaTercihPuani + hocaMiknatisPuani + bosGunPuani + blokBirlestirmePuani);
                                    anlikPuan = Math.Max(0, Math.Min(100, anlikPuan));

                                    buDersIcinIhtimaller.Add(new AtamaIhtimali { DerslikId = sinif.Id, Gun = gun, Saat = saatler[i], Puan = anlikPuan });
                                }
                            }
                        }
                    }

                   
                    if (buDersIcinIhtimaller.Any())
                    {
                        var enIyiIhtimal = buDersIcinIhtimaller.OrderByDescending(x => x.Puan).First();
                        int baslangicIndex = saatler.IndexOf(enIyiIhtimal.Saat);

                        for (int k = 0; k < suAnkiBlokSuresi; k++)
                        {
                            string eSaat = saatler[baslangicIndex + k];

                            nihaiProgram.Add(new DersProgrami
                            {
                                DonemId = aktifDonemId,
                                DersId = ders.Id,
                                DerslikId = enIyiIhtimal.DerslikId,
                                OgretimElemaniId = atanacakHoca.Id,
                                Gun = enIyiIhtimal.Gun,
                                SaatAraligi = eSaat,
                                AtamaTuru = blokTuru,
                                SubeKodu = aktifSube
                            });

                            // Global radarlara hızlıca işleyelim ki sonraki iterasyonlarda 0(1) hızında bulunsun
                            globalDerslikDolu.Add($"{enIyiIhtimal.DerslikId}-{enIyiIhtimal.Gun}-{eSaat}");
                            globalHocaDolu.Add($"{atanacakHoca.Id}-{enIyiIhtimal.Gun}-{eSaat}");
                        }
                    }
                    else
                    {
                        string hataNedeni = kapasitesiYetenDerslikler.Count == 0
                            ? $"Kapasite Yetersiz: Okulda {aktifOgrenciSayisi} kisiyi ayni anda alabilecek uygun sinif yok."
                            : "Atama Yapilamadi: Hoca/Ogrenci limit asimi, fiziksel kampüs mesafesi, kapali derslik veya bos saat kalmamasi.";

                        atanamayanDersler.Add(new AtanamayanDersLog
                        {
                            DersAdi = ders.DersAdi,
                            SubeKodu = aktifSube,
                            OgrenciSayisi = aktifOgrenciSayisi,
                            Gerekce = hataNedeni
                        });
                    }

                    islenmisToplamSaat += suAnkiBlokSuresi;
                }
            }

            if (nihaiProgram.Any())
            {
                _context.DersProgramlari.AddRange(nihaiProgram);
                _context.SaveChanges();
            }

            if (atanamayanDersler.Any())
            {
                _context.AddRange(atanamayanDersler);
                _context.SaveChanges();

                Console.WriteLine("\n[ DİKKAT: ATANAMAYAN DERSLER BULUNDU ]");
                foreach (var log in atanamayanDersler)
                {
                    Console.WriteLine($" {log.DersAdi} ({log.SubeKodu}) -> {log.Gerekce}");
                }
            }
        }
    }
}