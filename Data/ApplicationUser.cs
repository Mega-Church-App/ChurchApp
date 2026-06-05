using Microsoft.AspNetCore.Identity;
using ChurchApp.Data.Models;

namespace ChurchApp.Data
{
    public class ApplicationUser : IdentityUser
    {
        // One-to-One link to their church application/profile
        public virtual MemberProfile? Profile { get; set; }

        // One-to-Many links to their activity
        public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

        // Messages
        public virtual ICollection<ApplicationMessage> ReceivedMessages { get; set; } = new List<ApplicationMessage>();
        public virtual ICollection<ApplicationMessage> SentMessages { get; set; } = new List<ApplicationMessage>();
    }
}