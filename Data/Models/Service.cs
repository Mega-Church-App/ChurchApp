namespace ChurchApp.Data.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; } = new DateTime();
        public bool isActive { get; set; }
        public string QrCode { get; set; }
    }
}
