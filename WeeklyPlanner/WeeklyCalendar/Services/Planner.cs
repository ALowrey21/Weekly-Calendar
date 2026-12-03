using WeeklyCalendar.Models;

namespace WeeklyCalendar.Services;

public class Planner {
    //variables used in class
    private readonly PlannerStorage _storage;
    private List<Obligation> _obligations = new();
    private int _currentWeek = 1;

    //constructor
    public Planner(PlannerStorage storage) {
        _storage = storage;
        Load();
    }

    private void Save() {
        var data = new PlannerData();
        data.CurrentWeek = _currentWeek;
        data.Obligations = _obligations;
        _storage.Save(data);
    }

    private void Load() {
        PlannerData data = _storage.Load();
        _currentWeek = data.CurrentWeek;
        _obligations = data.Obligations;
    }

    public void Add(Obligation obligation) {
        obligation.StartWeek = _currentWeek;
        _obligations.Add(obligation);
        Save();
    }

    public void Update(Obligation obligation) {
       int i = _obligations.FindIndex(o => o.Id == obligation.Id);
        if (i != -1) {
            _obligations[i] = obligation;
        }
        Save();
    }

    public void Delete(Guid id) {
        Obligation? obligation = _obligations.Find(o => o.Id == id);
        if(obligation == null) {
            return;
        }
        if(obligation is Course) {
            _obligations.RemoveAll(o => o is Assignment a  && a.CourseID == id);
        }
        _obligations.RemoveAll(o => o.Id == id);
        Save();
    }

    public void RemoveForThisWeek(Guid id) {
        Obligation? obligation = _obligations.Find(o => o.Id == id);
        if( obligation != null) {
            obligation.RemovedThisWeek = true;
        }
        Save();
    }

    public void RestoreForThisWeek(Guid id) {
        Obligation? obligation = _obligations.Find(o => o.Id == id);
        if( obligation != null) {
            obligation.RemovedThisWeek = false;
        }
        Save();
    }

    public void StartNewWeek() {
        _currentWeek++;
        _obligations.RemoveAll(o => o.IsOneTime());

        foreach (var o in _obligations) {
            o.RemovedThisWeek = false;
        }
        Save();
    }

    public Obligation? GetById(Guid id) {
        return _obligations.Find(o => o.Id == id);
    }

    public int GetCurrentWeek() {
        return _currentWeek;
    }

    public List<Course> GetCourses() {
        List<Course> courses = _obligations.OfType<Course>().ToList();
        return courses;
        
    }

    public List<Assignment> GetAssignmentsForCourse(Guid courseID) {
        return _obligations.OfType<Assignment>().Where(a => a.CourseID == courseID).ToList();
    }

    public List<Obligation> GetScheduledThisWeek() {
        return _obligations.Where(o => o.IsActiveInWeek(_currentWeek) && o.IsScheduled()).ToList();
    }

    public List<Obligation> GetUnscheduledThisWeek() {
        return _obligations.Where(o => o.IsActiveInWeek(_currentWeek) && !o.IsScheduled()).ToList();
    }

    public List<Obligation> GetRemovedThisWeek() {
        return _obligations.Where(o => o.RemovedThisWeek).ToList();
    }

    public List<Obligation> FindOverlaps(Obligation obligation) {
        return _obligations.Where(o => o.OverlapsWith(obligation) && o.Id != obligation.Id && o.IsActiveInWeek(_currentWeek)).ToList();
    }
}