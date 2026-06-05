using ChurchApp.Data.Models;

namespace ChurchApp.Repository.IRepository
{
    public interface IAttendanceRecordRepo
    {
        Task<List<AttendanceRecord>> GetTodayAttendance();       // For the live scanner page
        Task<List<AttendanceRecord>> GetHistoricalAttendance();  // For the charts page
        Task SaveAttendance(AttendanceRecord attendanceRecord);

    }
}
