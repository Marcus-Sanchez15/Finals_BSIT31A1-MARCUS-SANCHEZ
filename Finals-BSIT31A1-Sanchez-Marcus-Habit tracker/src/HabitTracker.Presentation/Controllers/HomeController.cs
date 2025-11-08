using Microsoft.AspNetCore.Mvc;
using HabitTracker.Service.Interfaces;

namespace HabitTracker.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IHabitService _habitService;

    public HomeController(IHabitService habitService)
    {
        _habitService = habitService;
    }

    public async Task<IActionResult> Index()
    {
        var habits = await _habitService.GetAllHabitsAsync();
        return View(habits);
    }

    public IActionResult Privacy()
    {
        return View();
    }
}

