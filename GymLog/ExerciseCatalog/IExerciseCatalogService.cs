namespace GymLog.ExerciseCatalog;

public interface IExerciseCatalogService
{
    public Task<ExerciseCatalogEntry?> GetAsync(Guid id);
    public Task<List<ExerciseCatalogEntry>> GetAsync();
    public void Add(ExerciseCatalogEntry entry);
    public Task Save();
}