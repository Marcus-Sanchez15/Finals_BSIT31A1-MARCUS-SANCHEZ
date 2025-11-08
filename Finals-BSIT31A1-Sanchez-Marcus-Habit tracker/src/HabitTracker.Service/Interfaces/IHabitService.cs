using HabitTracker.Service.Models;

namespace HabitTracker.Service.Interfaces;

public interface IHabitService
{
    Task<IEnumerable<HabitDto>> GetAllHabitsAsync();
    Task<HabitDto?> GetHabitByIdAsync(int id);
    Task<HabitDto> CreateHabitAsync(string name, string description);
    Task<bool> UpdateHabitAsync(int id, string name, string description, bool isActive);
    Task<bool> DeleteHabitAsync(int id);
    Task<bool> MarkHabitCompleteAsync(int habitId, DateTime date);
    Task<bool> MarkHabitIncompleteAsync(int habitId, DateTime date);
    Task<ProgressChartData> GetProgressChartDataAsync(int habitId, int days = 30);
}

