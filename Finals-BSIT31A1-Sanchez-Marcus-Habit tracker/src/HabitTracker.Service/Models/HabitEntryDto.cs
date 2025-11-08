namespace HabitTracker.Service.Models;

public class HabitEntryDto
{
    public int Id { get; set; }
    public int HabitId { get; set; }
    public DateTime EntryDate { get; set; }
    public bool IsCompleted { get; set; }
    public string? Notes { get; set; }
}

