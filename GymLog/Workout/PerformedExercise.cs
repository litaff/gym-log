namespace GymLog.Workout;

using System.Text.Json.Serialization;

public class PerformedExercise
{
    public Guid ExerciseKey { get; }
    public List<PerformedSet> Sets { get; }

    public PerformedExercise(Guid exerciseKey)
    {
        ExerciseKey = exerciseKey;
        Sets = [];
    }

    [JsonConstructor]
    public PerformedExercise(Guid exerciseKey, List<PerformedSet> sets)
    {
        ExerciseKey = exerciseKey;
        Sets = sets;
    }
}