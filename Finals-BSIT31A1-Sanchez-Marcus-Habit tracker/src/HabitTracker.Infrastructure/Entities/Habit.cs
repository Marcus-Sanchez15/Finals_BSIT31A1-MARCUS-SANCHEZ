namespace HabitTracker.Infrastructure.Entities;

public class Habit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Navigation property
    public virtual ICollection<HabitEntry> Entries { get; set; } = new List<HabitEntry>();
}

