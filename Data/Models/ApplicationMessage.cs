using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChurchApp.Data.Models
{
    public class ApplicationMessage
    {
        [Key]
        public int Id { get; set; }

        // 1. The Member receiving the message
        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        // 2. The Admin sending the message
        [Required]
        public string AdminId { get; set; } = string.Empty;

        [ForeignKey(nameof(AdminId))]
        public virtual ApplicationUser? Admin { get; set; }

        public string Message { get; set; } = string.Empty;
        public DateTime SentDate { get; set; } = DateTime.UtcNow;
    }
}
