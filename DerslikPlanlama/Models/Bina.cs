namespace DerslikPlanlama.Models
{
    public class Bina
    {
        public int Id { get; set; }
        public string BinaAdi { get; set; }
        public string BinaKodu { get; set; }
        public string Adres { get; set; }
        public string KampusBilgisi  { get; set; }
        public string KonumBilgisi { get; set; }
        public string Aciklama { get; set; }
        public bool AktifMi {  get; set; }
    }
}
