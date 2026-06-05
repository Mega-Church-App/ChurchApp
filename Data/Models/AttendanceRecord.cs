using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ChurchApp.Data.Models
{
    public class AttendanceRecord
    {
        public int Id { get; set; }
        public string? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }
        public int? ServiceId { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Location { get; set; }
        [Required]
        public string Phone { get; set; }
        [Required]
        public DateTime TimeScanned { get; set; } = DateTime.UtcNow;
        public bool IsFirstTimer { get; set; }
    }
}
