namespace HabitTracker.Service.Models;

public class ProgressChartData
{
    public List<string> Labels { get; set; } = new();
    public List<int> CompletedData { get; set; } = new();
    public List<int> TotalData { get; set; } = new();
}

