namespace GymLog.Workout;

public interface IWorkoutService
{
    public Task Loading { get; }
    public Workout? Current { get; set; }
    public void Add(Workout workout);
    public Task<Workout?> GetAsync(Guid id);
    public Task<List<Workout>> GetAsync();
    public Task Save();
}