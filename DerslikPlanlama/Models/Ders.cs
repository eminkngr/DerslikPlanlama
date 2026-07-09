namespace DerslikPlanlama.Models
{
    public class Ders
    {
        public int Id { get; set; }
        public List<int> CatisanDersIdleri { get; set; } = new List<int>();
        public string DersKodu { get; set; }
        public string DersAdi { get; set; }
        public string OgretimTuru { get; set; }
        public string IstenenDerslikTuru { get; set; }
        public bool HaftaSonuDersiMi { get; set; }
        public string Bolum { get; set; }
        public List<string> HedefBolumler { get; set; } = new List<string>();
        public int SinifYil {  get; set; }
        public bool SecmeliMi { get; set; }
        public int TeorikSaat {  get; set; }
        public int UygulamaSaat { get; set; }
        public List<int> Bloklar { get; set; }
        public int AKTS {  get; set; }
        public int OgrenciSayisi { get; set; }
        public bool EngelliOgrenciVarMi { get; set; }
        public int OgretimElemaniId { get; set; }
        public bool CihazGerekiyorMu { get; set; }
        public int DonemId { get; set; }
        public  Donem Donem {  get; set; }
        public string Aciklama {  get; set; }

    }
}
