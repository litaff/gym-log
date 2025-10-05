namespace GymLog.Workout.Pages.ExerciseHistory;

using System.Collections.ObjectModel;
using ExerciseCatalog;
using Workout = GymLog.Workout.Workout;

public class ExerciseHistoryViewModel
{
    private readonly IWorkoutService workoutService;
    private readonly IExerciseCatalogService exerciseCatalogService;

    private PerformedExercise current;

    public ObservableCollection<PerformedExerciseDto> PerformedExercises { get; }

    public ExerciseHistoryViewModel(IWorkoutService workoutService, IExerciseCatalogService exerciseCatalogService)
    {
        if (workoutService.Current?.Current is null) throw new NullReferenceException("Entered execution before selection!");
        this.workoutService = workoutService;
        current = workoutService.Current!.Current!;
        this.exerciseCatalogService = exerciseCatalogService;
        PerformedExercises = [];
        workoutService.GetAsync().ContinueWith(task => FillHistory(task.Result));
    }

    private async void FillHistory(List<Workout> workouts)
    {
        foreach (var workout in workouts)
        {
            var exercise = workout.Exercises.Find(exercise => exercise.ExerciseKey == current.ExerciseKey);
            if (exercise is null) continue;
            if (workout.Date == workoutService.Current?.Date) continue;
            var catalog = await exerciseCatalogService.GetAsync(exercise.ExerciseKey);
            var dto = new PerformedExerciseDto(workout.Date, exercise.Sets, catalog is not null ? catalog.Name : exercise.ExerciseKey.ToString());
            PerformedExercises.Add(dto);
        }
    }
}