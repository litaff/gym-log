namespace GymLog.Workout.Pages.Workout;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ExerciseHistory;
using Workout = GymLog.Workout.Workout;

public partial class WorkoutDto : ObservableObject
{
    [ObservableProperty]
    private Guid id;
    [ObservableProperty]
    private DateTime date;
    [ObservableProperty]
    private ObservableCollection<HistoryExerciseDto> exercises;

    public WorkoutDto(Workout workout, List<HistoryExerciseDto> exercises)
    {
        Id = workout.Id;
        Date = workout.Date;
        Exercises = new ObservableCollection<HistoryExerciseDto>(exercises);
    }

    public void Update(List<HistoryExerciseDto> exerciseDtos)
    {
        Exercises.Clear();
        foreach (var performedExerciseDto in exerciseDtos)
        {
            Exercises.Add(performedExerciseDto);
        }
    }
}