using Microsoft.EntityFrameworkCore;
using HabitTracker.Infrastructure;
using HabitTracker.Infrastructure.Entities;
using HabitTracker.Service;
using HabitTracker.Service.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure Entity Framework with In-Memory Database
builder.Services.AddDbContext<HabitTrackerDbContext>(options =>
    options.UseInMemoryDatabase("HabitTrackerDb"));

// Register services
builder.Services.AddScoped<IHabitService, HabitService>();

var app = builder.Build();

// Seed initial data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<HabitTrackerDbContext>();
    SeedData(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static void SeedData(HabitTrackerDbContext context)
{
    if (!context.Habits.Any())
    {
        var habits = new List<Habit>
        {
            // 🧠 Mind & Mental Health
            new Habit { Name = "🧘 Meditate for 10 minutes", Description = "Daily meditation practice", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "📖 Read for 20 minutes", Description = "Read books or articles daily", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "✍️ Journal or gratitude log", Description = "Write in journal or list things you're grateful for", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "😌 No phone for 1 hour after waking up", Description = "Start your day without phone distractions", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "💤 Go to bed before [insert time]", Description = "Maintain consistent sleep schedule", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🌞 Spend 15 minutes in natural sunlight", Description = "Get natural light exposure daily", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            
            // 💪 Physical Health
            new Habit { Name = "🚶 Walk 10,000 steps", Description = "Daily step goal for physical activity", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🏋️ Exercise or stretch", Description = "Physical exercise or stretching routine", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "💧 Drink 8 glasses of water", Description = "Stay hydrated throughout the day", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🍎 Eat 3 servings of fruits/vegetables", Description = "Include healthy fruits and vegetables in meals", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🚫 No sugary drinks", Description = "Avoid sugary beverages", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🧍‍♂️ Correct posture check", Description = "Check and maintain good posture throughout the day", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            
            // 🎯 Productivity & Learning
            new Habit { Name = "📋 Plan the day / set priorities", Description = "Daily planning and priority setting", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "⏱️ Work in focused blocks (Pomodoro)", Description = "Use Pomodoro technique for focused work", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "📚 Learn something new", Description = "Daily learning activity or skill development", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🧹 Clean workspace for 10 minutes", Description = "Keep workspace organized and clean", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "📨 Clear email or message inbox", Description = "Maintain organized communication", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            
            // 💵 Finance & Career
            new Habit { Name = "💰 Track expenses", Description = "Record daily expenses and spending", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "💳 No unnecessary spending", Description = "Avoid impulse purchases", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "📈 Review budget or savings goal", Description = "Check financial progress and goals", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🧠 Work on a professional skill", Description = "Develop career-related skills", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "💼 Update resume/LinkedIn or portfolio", Description = "Keep professional profiles current", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            
            // ❤️ Relationships & Social
            new Habit { Name = "☎️ Call or text a loved one", Description = "Stay connected with family and friends", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🤗 Express gratitude to someone", Description = "Show appreciation to others", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "💬 Meet or check in with a friend", Description = "Maintain social connections", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🐶 Spend time with pets", Description = "Quality time with your pets", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "💌 Do one act of kindness", Description = "Perform a random act of kindness", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            
            // 🌿 Personal Growth & Lifestyle
            new Habit { Name = "📅 Reflect on weekly goals", Description = "Review and plan weekly objectives", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🎨 Do something creative", Description = "Engage in creative activities", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🧩 Try a new hobby or skill", Description = "Explore new interests and hobbies", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🚶 Take a mindful walk", Description = "Practice mindfulness while walking", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true },
            new Habit { Name = "🌙 Review progress before bed", Description = "Reflect on the day's accomplishments", CreatedDate = DateTime.UtcNow.AddDays(-30), IsActive = true }
        };

        context.Habits.AddRange(habits);
        context.SaveChanges();

        // Add some sample entries for a few habits to demonstrate tracking
        var entries = new List<HabitEntry>();
        var random = new Random();
        
        // Add entries for first 5 habits over the last 7 days
        for (int habitIndex = 0; habitIndex < Math.Min(5, habits.Count); habitIndex++)
        {
            for (int dayOffset = 0; dayOffset < 7; dayOffset++)
            {
                entries.Add(new HabitEntry
                {
                    HabitId = habits[habitIndex].Id,
                    EntryDate = DateTime.UtcNow.AddDays(-dayOffset).Date,
                    IsCompleted = random.Next(100) > 30 // 70% completion rate for demo
                });
            }
        }

        context.HabitEntries.AddRange(entries);
        context.SaveChanges();
    }
}

