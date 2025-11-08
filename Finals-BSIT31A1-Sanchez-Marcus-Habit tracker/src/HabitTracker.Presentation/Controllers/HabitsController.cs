using Microsoft.AspNetCore.Mvc;
using HabitTracker.Service.Interfaces;

namespace HabitTracker.Presentation.Controllers;

public class HabitsController : Controller
{
    private readonly IHabitService _habitService;

    public HabitsController(IHabitService habitService)
    {
        _habitService = habitService;
    }

    public async Task<IActionResult> Index()
    {
        var habits = await _habitService.GetAllHabitsAsync();
        return View(habits);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("Name", "Habit name is required.");
            return View();
        }

        await _habitService.CreateHabitAsync(name, description ?? string.Empty);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var habit = await _habitService.GetHabitByIdAsync(id);
        if (habit == null)
        {
            return NotFound();
        }

        var chartData = await _habitService.GetProgressChartDataAsync(id, 30);
        ViewBag.ChartData = chartData;
        
        return View(habit);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var habit = await _habitService.GetHabitByIdAsync(id);
        if (habit == null)
        {
            return NotFound();
        }

        return View(habit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string name, string description, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            ModelState.AddModelError("Name", "Habit name is required.");
            var habit = await _habitService.GetHabitByIdAsync(id);
            return View(habit);
        }

        var result = await _habitService.UpdateHabitAsync(id, name, description ?? string.Empty, isActive);
        if (!result)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _habitService.DeleteHabitAsync(id);
        if (!result)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleCompletion(int habitId, DateTime date, bool isCompleted)
    {
        if (isCompleted)
        {
            await _habitService.MarkHabitCompleteAsync(habitId, date);
        }
        else
        {
            await _habitService.MarkHabitIncompleteAsync(habitId, date);
        }

        return RedirectToAction(nameof(Details), new { id = habitId });
    }

    [HttpGet]
    public async Task<IActionResult> GetChartData(int id, int days = 30)
    {
        var chartData = await _habitService.GetProgressChartDataAsync(id, days);
        return Json(chartData);
    }
}

