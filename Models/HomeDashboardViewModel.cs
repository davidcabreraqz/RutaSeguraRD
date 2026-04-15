using RutaSeguraRD.Models;

namespace RutaSeguraRD.Models;

public class HomeDashboardViewModel
{
    public int TotalAccidentReports { get; set; }
    public int TotalSafetyTips { get; set; }
    public int TotalUsersReportsToday { get; set; }

    public List<SafetyTip> FeaturedTips { get; set; } = new();
    public List<AccidentReport> RecentReports { get; set; } = new();
}
