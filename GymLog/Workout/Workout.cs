namespace GymLog.Workout;

using System.Text.Json.Serialization;

public class Workout
{
    public Guid Id { get; }
    public DateTime Date { get; }
    
    public List<PerformedExercise> Exercises { get; }
    [JsonIgnore]
    public PerformedExercise? Current { get; private set; }

    public Workout()
    {
        Id = Guid.NewGuid();
        Date = DateTime.Now;
        Exercises = [];
    }

    [JsonConstructor]
    public Workout(Guid id, DateTime date, List<PerformedExercise> exercises)
    {
        Id = id;
        Date = date;
        Exercises = exercises;
    }

    public void SelectExercise(Guid key)
    {
        Current = Exercises.Find(exercise => exercise.ExerciseKey == key);
        if (Current is not null) return;
        Current = new PerformedExercise(key);
        Exercises.Add(Current);
    }
}