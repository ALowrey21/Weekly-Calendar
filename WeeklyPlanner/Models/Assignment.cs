namespace WeeklyCalendar.Models;

public class Assignment : Obligation {

    //variables used in Assignment
    public Guid CourseID { get; set; }
    public Days? DueDay { get; set; }

    public override List<string> Validate() {
        var errors = base.Validate();

        if(CourseID == Guid.Empty) {
            errors.Add("Choose a course for this assignment.");
        }

        if(DueDay != null && (!Enum.IsDefined(DueDay.Value) || DueDay.Value == Days.None)) {
            errors.Add("Choose one due day for the assignment.");
        }

        return errors;
    }
    
    public override string GetTypeName(){
        return "Assignment";
    }
}