namespace GymLog.ExerciseCatalog;

using System.Text.Json;

public class ExerciseCatalogService : IExerciseCatalogService
{
#if DEBUG
    private const string FILE_NAME = "debug_exercise_catalog.json";
#else
    private const string FILE_NAME = "exercise_catalog.json";
#endif
    
    private List<ExerciseCatalogEntry> entries;
    private Task loading;

    private string FilePath => Path.Combine(FileSystem.AppDataDirectory, FILE_NAME);

    public ExerciseCatalogService()
    {
        entries = [];
        loading = Load();
    }
    
    public async Task<ExerciseCatalogEntry?> GetAsync(Guid id)
    {
        await loading;
        return entries.Find(entry => entry.Id == id);
    }

    public async Task<List<ExerciseCatalogEntry>> GetAsync()
    {
        await loading;
        return entries.ToList();
    }

    public void Add(ExerciseCatalogEntry entry)
    {
        entries.Add(entry);
    }

    public async Task Save()
    {
        entries = entries.OrderBy(entry => entry.Name).ToList();
        var json = JsonSerializer.Serialize(entries);
        await File.WriteAllTextAsync(FilePath, json);
    }

    private async Task Load()
    {
        if (!File.Exists(FilePath)) return;

        var json = await File.ReadAllTextAsync(FilePath);
        var data = JsonSerializer.Deserialize<List<ExerciseCatalogEntry>>(json);
        
        if (data is null) return;

        entries = data.OrderBy(entry => entry.Name).ToList();
    }
}