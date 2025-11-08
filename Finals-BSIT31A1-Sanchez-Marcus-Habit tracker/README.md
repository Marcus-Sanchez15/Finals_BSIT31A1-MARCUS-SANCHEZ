# Habit Tracker Application

A comprehensive habit tracking application built with ASP.NET Core MVC, Entity Framework Core, and in-memory database.

## Project Structure

The project follows a clean architecture pattern with three main layers:

### 1. Presentation Layer (`HabitTracker.Presentation`)
- **Controllers**: `HomeController`, `HabitsController`
- **Views**: Razor views for displaying and managing habits
- **wwwroot**: Static files (CSS, JavaScript)

### 2. Infrastructure Layer (`HabitTracker.Infrastructure`)
- **DbContext**: `HabitTrackerDbContext` - Entity Framework Core context
- **Entities**: 
  - `Habit` - Represents a habit with name, description, and metadata
  - `HabitEntry` - Represents daily entries for habit completion tracking
- **Database**: Uses in-memory database for development

### 3. Service Layer (`HabitTracker.Service`)
- **Interfaces**: `IHabitService` - Service contract
- **Services**: `HabitService` - Business logic implementation
- **Models**: DTOs for data transfer (`HabitDto`, `HabitEntryDto`, `ProgressChartData`)

## Features

- ✅ **Create Habits**: Users can define daily habits with name and description
- ✅ **Track Completions**: Mark habits as complete or incomplete for any day
- ✅ **Streak Tracking**: 
  - Current streak calculation
  - Longest streak tracking
- ✅ **Progress Charts**: Visual representation of habit completion over the last 30 days using Chart.js
- ✅ **Statistics**: 
  - Total completions
  - Completion rate percentage
- ✅ **CRUD Operations**: Full Create, Read, Update, Delete functionality for habits

## Technologies Used

- **.NET 8.0**
- **ASP.NET Core MVC**
- **Entity Framework Core 8.0**
- **Entity Framework Core In-Memory Database**
- **Bootstrap 5.3** (via CDN)
- **Chart.js 4.4** (via CDN)
- **jQuery 3.6** (via CDN)

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code (or any IDE that supports .NET)

### Running the Application

1. Navigate to the Presentation layer:
   ```bash
   cd src/HabitTracker.Presentation
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the application:
   ```bash
   dotnet run
   ```

4. Open your browser and navigate to:
   ```
   https://localhost:5001
   ```
   or
   ```
   http://localhost:5000
   ```

### Building the Solution

From the root directory:
```bash
dotnet build HabitTracker.sln
```

## Database

The application uses **Entity Framework Core In-Memory Database**. This means:
- Data is stored in memory and will be lost when the application stops
- Perfect for development and testing
- No database setup required
- Sample data is seeded on application startup

## Key Implementation Details

### Streak Calculation
- **Current Streak**: Counts consecutive days from today backwards where the habit was completed
- **Longest Streak**: Calculates the maximum consecutive days the habit was completed historically

### Progress Chart
- Displays completion data for the last 30 days
- Uses Chart.js for visualization
- Shows daily completion status (1 = completed, 0 = not completed)

### Service Layer Pattern
- All business logic is encapsulated in the Service layer
- Controllers depend on `IHabitService` interface (Dependency Injection)
- Easy to test and maintain

## Project Architecture

```
HabitTracker/
├── src/
│   ├── HabitTracker.Presentation/     # MVC Application
│   │   ├── Controllers/
│   │   ├── Views/
│   │   └── wwwroot/
│   ├── HabitTracker.Infrastructure/   # Data Access
│   │   ├── Entities/
│   │   └── HabitTrackerDbContext.cs
│   └── HabitTracker.Service/         # Business Logic
│       ├── Interfaces/
│       ├── Models/
│       └── HabitService.cs
└── HabitTracker.sln
```

## Assignment Requirements Met

✅ **EF Core Implementation**: Entity Framework Core 8.0 with DbContext  
✅ **In-Memory Database**: Configured in `Program.cs`  
✅ **Project Structure**: 
   - Presentation Layer (MVC)
   - Infrastructure (DbContext and Entities)
   - Service Layer (with interfaces)  
✅ **Daily Habits**: Users can define habits  
✅ **Streak Tracking**: Current and longest streak calculations  
✅ **Progress Charts**: Visual charts showing completion over time  

## License

This project is created for educational purposes.

