namespace GymLog.Workout.Pages.SelectedExercise;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ExerciseCatalog;
using ExerciseExecution;
using ExerciseHistory;

public partial class SelectedExercisePageViewModel : ObservableObject
{
    private readonly IWorkoutService workoutService;
    private readonly IExerciseCatalogService exerciseCatalogService;

    [ObservableProperty]
    private int selectedViewModelIndex;
    [ObservableProperty]
    private string exerciseName;
    
    public ObservableCollection<ContentView> Tabs { get; }

    public SelectedExercisePageViewModel(IWorkoutService workoutService,
        IExerciseCatalogService exerciseCatalogService, ExerciseExecutionView executionView, ExerciseHistoryView historyView)
    {
        if (workoutService.Current?.Current is null) throw new NullReferenceException("Entered execution before selection!");
        Tabs = [executionView, historyView];
        this.workoutService = workoutService;
        this.exerciseCatalogService = exerciseCatalogService;
        var current = workoutService.Current!.Current!;
        ExerciseName = "";
        exerciseCatalogService.GetAsync(current.ExerciseKey).ContinueWith(task =>
        {
            if (!task.IsCompleted) return;
            ExerciseName = task.Result is not null ? task.Result.Name : current.ExerciseKey.ToString();
        });
    }
}