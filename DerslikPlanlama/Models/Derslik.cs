namespace DerslikPlanlama.Models
{
    public class Derslik
    {
        public int Id { get; set; }
        public string Ad {  get; set; }
        public int BinaID { get; set; }
        public string BinaAdi { get; set; }
        public string KampusAdi { get; set; }
        public Bina Bina { get; set; }
        public int Kat {  get; set; }
        public int Kapasite { get; set; }
        public int CihazSayisi { get; set; }
        public string DerslikTuru{ get; set; }
        public string DonanimBilgisi { get; set; }
        public bool KulllanilabilirMi {  get; set; }
        public bool EngelliErisimiVarMi { get; set; }
        public string Aciklama {  get; set; }
        public string KullanilmayanSaatlerJson { get; set; }
        public string UygunOlmayanSaatlerJson { get; set; }
    }
}
