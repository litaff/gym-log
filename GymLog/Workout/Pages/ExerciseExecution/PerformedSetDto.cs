namespace GymLog.Workout.Pages.ExerciseExecution;

using CommunityToolkit.Mvvm.ComponentModel;

public partial class PerformedSetDto : ObservableObject
{
    [ObservableProperty]
    private int index;
    [ObservableProperty]
    private int reps;
    [ObservableProperty]
    private float weight;
    [ObservableProperty]
    private bool markedDelete;
}