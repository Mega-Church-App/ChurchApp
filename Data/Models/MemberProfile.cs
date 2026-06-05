using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static ChurchApp.Data.Models.Records.MemberProfilesRec;

namespace ChurchApp.Data.Models
{
    public enum AccountStatus
    {
        Pending,
        Confirmed,
        Suspended
    }

    public class MemberProfile
    {
        [Key]
        public int Id { get; set; }

        public AccountStatus Status { get; set; } = AccountStatus.Pending;

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [Required]
        public PersonalDetails? personalDetails { get; set; }

        [Required]
        public ContactInfo? contactInfo { get; set; }

        public ChurchBackground? churchBackground { get; set; }

        [Required]
        public EmergencyContactInfo? emergencyContactInfo { get; set; }

        [Required]
        public BaptismInfo? baptismInfo { get; set; }

        public DepartmentInfo? departmentInfo { get; set; }
    }
}