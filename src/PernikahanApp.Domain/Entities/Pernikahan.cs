namespace PernikahanApp.Domain.Entities
{
    public sealed class Pernikahan
    {
        public int Id { get; set; }
        public string NamaSuami { get; set; } = "";
        public string NamaIstri { get; set; } = "";
        public DateTime TanggalNikah { get; set; }
        public string Alamat { get; set; } = "";
    }
}
