using Microsoft.EntityFrameworkCore;
using HabitTracker.Infrastructure;
using HabitTracker.Infrastructure.Entities;
using HabitTracker.Service.Interfaces;
using HabitTracker.Service.Models;

namespace HabitTracker.Service;

public class HabitService : IHabitService
{
    private readonly HabitTrackerDbContext _context;

    public HabitService(HabitTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<HabitDto>> GetAllHabitsAsync()
    {
        var habits = await _context.Habits
            .Include(h => h.Entries)
            .OrderByDescending(h => h.CreatedDate)
            .ToListAsync();

        return habits.Select(h => MapToDto(h));
    }

    public async Task<HabitDto?> GetHabitByIdAsync(int id)
    {
        var habit = await _context.Habits
            .Include(h => h.Entries)
            .FirstOrDefaultAsync(h => h.Id == id);

        return habit == null ? null : MapToDto(habit);
    }

    public async Task<HabitDto> CreateHabitAsync(string name, string description)
    {
        var habit = new Habit
        {
            Name = name,
            Description = description,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        _context.Habits.Add(habit);
        await _context.SaveChangesAsync();

        return MapToDto(habit);
    }

    public async Task<bool> UpdateHabitAsync(int id, string name, string description, bool isActive)
    {
        var habit = await _context.Habits.FindAsync(id);
        if (habit == null)
            return false;

        habit.Name = name;
        habit.Description = description;
        habit.IsActive = isActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteHabitAsync(int id)
    {
        var habit = await _context.Habits.FindAsync(id);
        if (habit == null)
            return false;

        _context.Habits.Remove(habit);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MarkHabitCompleteAsync(int habitId, DateTime date)
    {
        var normalizedDate = date.Date;
        
        var entry = await _context.HabitEntries
            .FirstOrDefaultAsync(e => e.HabitId == habitId && e.EntryDate.Date == normalizedDate);

        if (entry == null)
        {
            entry = new HabitEntry
            {
                HabitId = habitId,
                EntryDate = normalizedDate,
                IsCompleted = true
            };
            _context.HabitEntries.Add(entry);
        }
        else
        {
            entry.IsCompleted = true;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MarkHabitIncompleteAsync(int habitId, DateTime date)
    {
        var normalizedDate = date.Date;
        
        var entry = await _context.HabitEntries
            .FirstOrDefaultAsync(e => e.HabitId == habitId && e.EntryDate.Date == normalizedDate);

        if (entry != null)
        {
            entry.IsCompleted = false;
            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }

    public async Task<ProgressChartData> GetProgressChartDataAsync(int habitId, int days = 30)
    {
        var endDate = DateTime.UtcNow.Date;
        var startDate = endDate.AddDays(-days + 1);

        var entries = await _context.HabitEntries
            .Where(e => e.HabitId == habitId && e.EntryDate >= startDate && e.EntryDate <= endDate)
            .OrderBy(e => e.EntryDate)
            .ToListAsync();

        var chartData = new ProgressChartData();
        var currentDate = startDate;

        while (currentDate <= endDate)
        {
            chartData.Labels.Add(currentDate.ToString("MM/dd"));
            var entry = entries.FirstOrDefault(e => e.EntryDate.Date == currentDate);
            chartData.CompletedData.Add(entry?.IsCompleted == true ? 1 : 0);
            chartData.TotalData.Add(1);
            currentDate = currentDate.AddDays(1);
        }

        return chartData;
    }

    private HabitDto MapToDto(Habit habit)
    {
        var entries = habit.Entries.Where(e => e.IsCompleted).OrderByDescending(e => e.EntryDate).ToList();
        
        // Calculate current streak
        int currentStreak = 0;
        var today = DateTime.UtcNow.Date;
        var checkDate = today;
        
        while (true)
        {
            var entry = entries.FirstOrDefault(e => e.EntryDate.Date == checkDate);
            if (entry != null && entry.IsCompleted)
            {
                currentStreak++;
                checkDate = checkDate.AddDays(-1);
            }
            else
            {
                break;
            }
        }

        // Calculate longest streak
        int longestStreak = 0;
        int tempStreak = 0;
        var sortedEntries = entries.OrderBy(e => e.EntryDate).ToList();
        
        for (int i = 0; i < sortedEntries.Count; i++)
        {
            if (i == 0 || sortedEntries[i].EntryDate.Date == sortedEntries[i - 1].EntryDate.Date.AddDays(1))
            {
                tempStreak++;
            }
            else
            {
                longestStreak = Math.Max(longestStreak, tempStreak);
                tempStreak = 1;
            }
        }
        longestStreak = Math.Max(longestStreak, tempStreak);

        // Calculate completion rate
        var totalDays = (DateTime.UtcNow.Date - habit.CreatedDate.Date).Days + 1;
        var completionRate = totalDays > 0 ? (double)entries.Count / totalDays * 100 : 0;

        return new HabitDto
        {
            Id = habit.Id,
            Name = habit.Name,
            Description = habit.Description,
            CreatedDate = habit.CreatedDate,
            IsActive = habit.IsActive,
            CurrentStreak = currentStreak,
            LongestStreak = longestStreak,
            TotalCompletions = entries.Count,
            CompletionRate = Math.Round(completionRate, 2)
        };
    }
}

