using WeeklyCalendar.Models;

namespace WeeklyCalendar.Services;

public class PlannerData {
    //variabels used in PlannerData
    public int CurrentWeek { get; set; } = 1;
    public List<Obligation> Obligations { get; set; } = new();

}