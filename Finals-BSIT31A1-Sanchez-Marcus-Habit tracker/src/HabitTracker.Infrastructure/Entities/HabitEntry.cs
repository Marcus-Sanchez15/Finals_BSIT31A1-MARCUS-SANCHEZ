namespace HabitTracker.Infrastructure.Entities;

public class HabitEntry
{
    public int Id { get; set; }
    public int HabitId { get; set; }
    public DateTime EntryDate { get; set; }
    public bool IsCompleted { get; set; }
    public string? Notes { get; set; }
    
    // Navigation property
    public virtual Habit Habit { get; set; } = null!;
}

