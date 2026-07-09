namespace DerslikPlanlama.Models
{
    public class DersProgrami
    {
        public int Id { get; set; }
        public int DonemId { get; set; }
        public Donem Donem { get; set; }
        public int DersId { get; set; }
        public Ders Ders { get; set; }
        public string SubeKodu { get; set; } = "Tek Şube";
        public int DerslikId { get; set; }
        public Derslik Derslik { get; set; }
        public int OgretimElemaniId { get; set; }
        public OgretimElemani OgretimElemani { get; set; }
        
        public string Gun {  get; set; }
        public string SaatAraligi { get; set; }
        public string AtamaTuru { get; set; }

    }
}
