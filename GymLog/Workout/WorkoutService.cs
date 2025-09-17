namespace GymLog.Workout;

using System.Text.Json;

public class WorkoutService : IWorkoutService
{
#if DEBUG
    private const string FILE_NAME = "debug_workouts.json";
#else
    private const string FILE_NAME = "workouts.json";
#endif

    private Workout? current;
    public Workout? Current
    {
        get => current;
        set
        {
            if (value is null || !workouts.Contains(value))
            {
                current = null;
                return;
            }

            current = value;
        }
    }
    private List<Workout> workouts;
    
    public Task Loading { get; }
    private string FilePath => Path.Combine(FileSystem.AppDataDirectory, FILE_NAME);

    public WorkoutService()
    {
        workouts = [];
        Loading = Load();
        Current = null;
    }

    public async Task<Workout?> GetAsync(Guid id)
    {
        await Loading;
        return workouts.Find(workout => workout.Id == id);
    }

    public async Task<List<Workout>> GetAsync()
    {
        await Loading;
        return workouts.ToList();
    }

    public void Add(Workout workout)
    {
        if (workouts.Any(wk => wk.Id == workout.Id)) return;
        current = null;
        workouts.Add(workout);
    }

    public async Task Save()
    {
        workouts = workouts.OrderByDescending(workout => workout.Date).ToList();
        var json = JsonSerializer.Serialize(workouts);
        await File.WriteAllTextAsync(FilePath, json);
    }

    private async Task Load()
    {
        if (!File.Exists(FilePath)) return;

        var json = await File.ReadAllTextAsync(FilePath);
        var data = JsonSerializer.Deserialize<List<Workout>>(json);
        
        if (data is null) return;
        
        workouts = data.Where(workout => workout.Exercises.Any(exercise => exercise.Sets.Count > 0)).ToList();
        workouts = workouts.OrderByDescending(workout => workout.Date).ToList();
    }
}