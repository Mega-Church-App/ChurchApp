using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChurchApp.Data.Models
{
    public class Transaction
    {
        public int Id { get; set; }
       [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }
        public decimal Amount { get; set; }
        
        public string Currency { get; set; }
        public string PaymentProvider { get; set; }
        public string status { get; set; }
        public int CategoryId { get; set; }
    }
}
