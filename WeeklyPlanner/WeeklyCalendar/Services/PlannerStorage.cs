using System.Text.Json;

namespace WeeklyCalendar.Services;

public class PlannerStorage {
    //variables used in PlannerStorage
    private readonly string _filePath;

    public PlannerStorage(string filePath) {
        _filePath = filePath;
    }

    public void Save(PlannerData data) {
        string text = JsonSerializer.Serialize(data);
        File.WriteAllText(_filePath, text);
    }

    public PlannerData Load() {
        if(!File.Exists(_filePath)) {
            return new PlannerData();
        } else {
            string text = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<PlannerData>(text) ?? new PlannerData();
        }

    }
}