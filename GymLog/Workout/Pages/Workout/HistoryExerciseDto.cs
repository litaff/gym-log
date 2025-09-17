namespace GymLog.Workout.Pages.Workout;

using CommunityToolkit.Mvvm.ComponentModel;
using ExerciseHistory;

public partial class HistoryExerciseDto : PerformedExerciseDto
{
    [ObservableProperty]
    private bool notLast;
    
    public HistoryExerciseDto(DateTime date, List<PerformedSet> sets, string name) : base(date, sets, name)
    {
        NotLast = true;
    }
}