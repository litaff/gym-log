namespace GymLog.Workout.Pages.ExerciseSelection;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExerciseCatalog;
using ExerciseExecution;
using SelectedExercise;

public partial class ExerciseSelectionPageViewModel : ObservableObject
{
    private readonly IExerciseCatalogService exerciseCatalogService;
    private readonly IWorkoutService workoutService;

    [ObservableProperty]
    private string exerciseName;
    
    public ObservableCollection<ExerciseSelectionDto> AvailableExercises { get; }

    public ExerciseSelectionPageViewModel(IExerciseCatalogService exerciseCatalogService, IWorkoutService workoutService)
    {
        this.exerciseCatalogService = exerciseCatalogService;
        this.workoutService = workoutService;

        AvailableExercises = [];
        exerciseCatalogService.GetAsync().ContinueWith(task =>
        {
            if (!task.IsCompleted) return;
            foreach (var entry in task.Result)
            {
                AvailableExercises.Add(new ExerciseSelectionDto(entry));
            }
        });
        ExerciseName = "";
        if (workoutService.Current is null) return;
        var date = workoutService.Current.Date;
        ExerciseName = $"{date.DayOfWeek}, {date.ToShortTimeString()}";
    }

    [RelayCommand]
    private void ExerciseSelected(ExerciseSelectionDto? dto)
    {
        if (dto is null) return;

        var currentWorkout = workoutService.Current;
        if (currentWorkout is null) return;
        
        currentWorkout.SelectExercise(dto.Id);
        Shell.Current.GoToAsync(nameof(SelectedExercisePage));
    }
}