namespace WeeklyCalendar.Models;

public class Course : Obligation {  
    public Course() {
        RepeatEveryWeeks = 1;
    }

    public override string GetTypeName() {
        return "Course";
    }
}