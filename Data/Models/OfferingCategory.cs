using System.ComponentModel.DataAnnotations;

namespace ChurchApp.Data.Models
{
    public class OfferingCategory
    {
        [Key]
        public int Id { get; set; }
        public string CategoryName { get; set; }
    }
}
