namespace GymLog.Workout;

using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class PerformedSet : ObservableObject
{
    [ObservableProperty]
    private int reps;
    [ObservableProperty]
    private float weight;
    
    [JsonConstructor]
    public PerformedSet(int reps, float weight)
    {
        Reps = reps;
        Weight = weight;
    }
}