namespace GymLog.Workout.Pages.ExerciseHistory;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ExerciseExecution;

public partial class PerformedExerciseDto : ObservableObject
{
    [ObservableProperty]
    private DateTime date;
    [ObservableProperty]
    private string name;
    [ObservableProperty]
    private ObservableCollection<PerformedSetDto> sets;

    public PerformedExerciseDto(DateTime date, List<PerformedSet> sets, string name)
    {
        Date = date;
        Name = name;
        Sets = [];
        for (var i = 0; i < sets.Count; i++)
        {
            Sets.Add(new PerformedSetDto
            {
                Index = i + 1,
                Reps = sets[i].Reps,
                Weight = sets[i].Weight
            });
        }
    }
}