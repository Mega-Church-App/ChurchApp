using ChurchApp.Data;
using ChurchApp.Data.Models;
using ChurchApp.Repository.IRepository;
using Firebase.Database;
using Firebase.Database.Query;
using Microsoft.EntityFrameworkCore;

namespace ChurchApp.Repository
{
    public class AttendanceRecordRepo : IAttendanceRecordRepo
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
        private readonly FirebaseClient _firebaseClient;

        public AttendanceRecordRepo(IDbContextFactory<ApplicationDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
            _firebaseClient = new FirebaseClient("https://lead-tracker-app-10ad9-default-rtdb.europe-west1.firebasedatabase.app/");
        }

        public async Task SaveAttendance(AttendanceRecord attendanceRecord)
        {
            using var context = await _dbFactory.CreateDbContextAsync();
            context.AttendanceRecords.Add(attendanceRecord);
            await context.SaveChangesAsync();
            try
            {
                await _firebaseClient
                    .Child("attendees")
                    .PostAsync(attendanceRecord);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Firebase Sync Failed: {ex.Message}");
            }
        }

        public async Task<List<AttendanceRecord>> GetTodayAttendance()
        {
            // Fetches ONLY the people who checked in today.
            // This keeps your live scanner page incredibly fast and lightweight.
            var today = DateTime.UtcNow.Date;

            using var context = await _dbFactory.CreateDbContextAsync();

            return await context.AttendanceRecords
                .Where(a => a.TimeScanned.Date == today)
                .OrderByDescending(a => a.TimeScanned)
                .ToListAsync();
        }

        public async Task<List<AttendanceRecord>> GetHistoricalAttendance()
        {
            // Fetches EVERYTHING. 
            // You will only call this method on your AttendanceCharts.razor page.
            using var context = await _dbFactory.CreateDbContextAsync();

            return await context.AttendanceRecords
                .OrderBy(a => a.TimeScanned)
                .ToListAsync();
        }
    }
}
