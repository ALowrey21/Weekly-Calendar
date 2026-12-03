using System.Text.Json;
using System.Text.Json.Serialization;

namespace WeeklyCalendar.Services;

public class PlannerStorage {
    //variables used in PlannerStorage
    private readonly string _filePath;
    // How the JSON is written: indented, and enums as text ("Mon, Wed") instead of numbers
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public PlannerStorage(string filePath) {
        _filePath = filePath;
    }

    public void Save(PlannerData data) {
        string text = JsonSerializer.Serialize(data, _jsonOptions);
        File.WriteAllText(_filePath, text);
    }

    public PlannerData Load() {
        if(!File.Exists(_filePath)) {
            return new PlannerData();
        } else {
            string text = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<PlannerData>(text, _jsonOptions) ?? new PlannerData();
        }

    }
}